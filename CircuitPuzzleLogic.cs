using System.Collections.Generic;
using UnityEngine;

public class CircuitPuzzleLogic : MonoBehaviour
{
    [SerializeField] private CircuitPuzzle CurrentPuzzle;
    [SerializeField] private GameObject[] Grid;
   
    [SerializeField] private PuzzleController PuzzleController;

    [SerializeField] private AudioSource AS;
    [SerializeField] private AudioClip Correct;
    [SerializeField] private AudioClip Incorrect;

    public void StartPuzzle()
    {
        transform.GetChild(0).gameObject.SetActive(true);

        for (int i = 0; i < Grid.Length; i++) // Set the UI of the puzzle to match what was preset for the level
        {
            var wire = Grid[i].transform.GetChild(0);
            wire.GetComponent<WirePuzzleScript>().SelectedShape = CurrentPuzzle.CircuitShapes[i];
            wire.GetComponent<RectTransform>().localEulerAngles = CurrentPuzzle.StartingRotations[i];
            wire.GetComponent<WirePuzzleScript>().SetupWire();
        }
    }

    public void ValidatePuzzle()
    {
        var finished = false; // Stops the while loop if all end points are found or if dead ended with no more crossroads
        var result = false;
        var targetsFound = new List<int>(); // Hold all the end points found

        var prevCheck = -10; // Starts at -10 to check source only once else the while loop keeps repeating
        var prevRot = -1;

        var currentCheck = CurrentPuzzle.sourcePos;
        var crossRoads = new Stack<CrossRoadsSave>(); // Stack so if a dead end is found we retrace the steps and check all remaining unexplored paths starting from the latest one

        while (!finished)
        {
            var wire = Grid[currentCheck].transform.GetChild(0).GetComponent<RectTransform>(); // Get the current wire
            int shape = CurrentPuzzle.CircuitShapes[currentCheck];

            int currentRot = Mathf.RoundToInt(wire.localEulerAngles.z / 90f) * 90 % 360; // Find it's current rotation in the range of 0 - 360 in steps of 90
            var connects = false;
            var checkResult = new Vector3Int();

            switch (shape)
            {
                case 0: // Straight
                    // Rot 0/180 points left and right
                    // Rot 90/270 points up and down

                    connects = false;
                    checkResult = new Vector3Int();
                    switch (currentRot) // Checks if the wire connects to the previous wire
                    {
                        case 0:
                            if (prevRot == 180 || prevRot == 0)
                            {
                                connects = true;
                            }
                            break;
                        case 90:
                            if (prevRot == 270 || prevRot == 90)
                            {
                                connects = true;
                            }
                            break;
                        case 180:
                            if (prevRot == 180 || prevRot == 0)
                            {
                                connects = true;
                            }
                            break;
                        case 270:
                            if (prevRot == 270 || prevRot == 90)
                            {
                                connects = true;
                            }
                            break;
                    }

                    if(connects)
                    {
                        checkResult = checkNewWirePlausability(currentCheck, (prevRot / 90)); // Check if the tile in the direction pointed to is outside of the grid
                    }
                    else
                    {
                        checkResult.x = -1;
                    }

                    currentCheck = checkResult.x;
                    prevCheck = checkResult.y;
                    prevRot = checkResult.z;

                    break;

                case 1: // Angle
                    // Rot 0 points down and right
                    // Rot 90 points up and right
                    // Rot 180 points up and left
                    // Rot 270 points down and left
                    connects = false;
                    checkResult = new Vector3Int();
                    switch (currentRot) // Checks if the wire connects to the previous wire
                    {
                        case 0:
                            if (prevRot == 90) // Check if connection was upwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 0);
                            }
                            
                            else if (prevRot == 180) // Check if connection was to the left
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3);
                            }
                            break;
                        case 90:
                            if (prevRot == 180) // Check if connection was to the left
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 1);
                            }
                            else if (prevRot == 270) // Check if connection was downwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 0);
                            }
                            break;
                        case 180:
                            if (prevRot == 0) // Check if connection was to the right
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 1);
                            }
                            else if (prevRot == 270) // Check if connection was downwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 2);
                            }
                            break;
                        case 270:
                            if (prevRot == 0) // Check if connection was to the right
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3);
                            }
                            else if (prevRot == 90) // Check if connection was upwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 2);
                            }
                            break;
                    }

                    if (!connects)
                    {
                        checkResult.x = -1;
                    }

                    currentCheck = checkResult.x;
                    prevCheck = checkResult.y;
                    prevRot = checkResult.z;
                    break;
                case 2: // T
                    // Rot 0 ignores up
                    // Rot 90 ignores left
                    // Rot 180 ignores down
                    // Rot 270 ignores right
                    connects = false;
                    checkResult = new Vector3Int();
                    switch (currentRot) // Checks if the wire connects to the previous wire
                    {
                        case 0:
                            if (prevRot == 0) // Check if connection was to the right
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3); // Check to the downwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 0; // Check to the right needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 90) // Check if connection was upwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 0); // Check to the right

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 180) // Check if connection was to the left
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3); // Check downwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            break;
                        case 90:
                            if (prevRot == 90) // Check if connection was upwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 0); // Check to the right

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            } 
                            else if (prevRot == 180) // Check if connection was to the left
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3); // Check downwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 270) // Check if connection was downwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3); // Check downwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 0; // Check to the right needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            break;
                        case 180:
                            if (prevRot == 0) // Check if connection was to the right
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 1); // Check upwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 0; // Check to the right needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 270) // Check if connection was downwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 0); // Check to the right

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 180) // Check if connection was to the left
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 1);// Check upwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            break;
                        case 270:
                            if (prevRot == 0) // Check if connection was to the right
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3); // Check downwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 90) // Check if connection was upwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 1); // Check upwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            else if (prevRot == 270) // Check if connection was downwards
                            {
                                connects = true;
                                checkResult = checkNewWirePlausability(currentCheck, 3); // Check downwards

                                CrossRoadsSave crossroad = new CrossRoadsSave();
                                crossroad.currentCheck = currentCheck;
                                crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                                crossRoads.Push(crossroad);
                            }
                            break;
                    }

                    if (!connects)
                    {
                        checkResult.x = -1;
                    }

                    currentCheck = checkResult.x;
                    prevCheck = checkResult.y;
                    prevRot = checkResult.z;
                    break;
                case 3: // Cross (always correct regardless of rotation)
                    connects = true;
                    checkResult = new Vector3Int();
                    if (prevRot == 0) // Check if connection was to the right
                    {
                        checkResult = checkNewWirePlausability(currentCheck, 3); // Check to the downwards

                        CrossRoadsSave crossroad = new CrossRoadsSave();
                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 0; // Check to the right needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);

                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);
                    }
                    else if (prevRot == 90) // Check if connection was upwards
                    {
                        checkResult = checkNewWirePlausability(currentCheck, 0); // Check to the right

                        CrossRoadsSave crossroad = new CrossRoadsSave();
                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);

                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);
                    }
                    else if (prevRot == 180) // Check if connection was to the left
                    {
                        checkResult = checkNewWirePlausability(currentCheck, 3); // Check downwards

                        CrossRoadsSave crossroad = new CrossRoadsSave();
                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);

                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);
                    }
                    else if (prevRot == 270) // Check if connection was upwards
                    {
                        checkResult = checkNewWirePlausability(currentCheck, 0); // Check to the right

                        CrossRoadsSave crossroad = new CrossRoadsSave();
                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 2; // Check to the left needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);

                        crossroad.currentCheck = currentCheck;
                        crossroad.dirToCheck = 1; // Check upwards needs to be put into a stack to revisit later on if we meet a deadend

                        crossRoads.Push(crossroad);
                    }

                    if (!connects)
                    {
                        checkResult.x = -1;
                    }

                    currentCheck = checkResult.x;
                    prevCheck = checkResult.y;
                    prevRot = checkResult.z;
                    break;

                case 4: // Input
                    // Rot 0 points right
                    // Rot 90 points up
                    // Rot 180 points left
                    // Rot 270 points down

                    if(prevCheck == -10)
                    {
                        checkResult = new Vector3Int();
                        switch (currentRot) // Check if the wire is connected to anything
                        {
                            case 0:
                                checkResult = checkNewWirePlausability(currentCheck, 0);
                                break;
                            case 90:
                                checkResult = checkNewWirePlausability(currentCheck, 1);
                                break;
                            case 180:
                                checkResult = checkNewWirePlausability(currentCheck, 2);
                                break;
                            case 270:
                                checkResult = checkNewWirePlausability(currentCheck, 3);
                                break;
                        }

                        currentCheck = checkResult.x;
                        prevCheck = checkResult.y;
                        prevRot = checkResult.z;
                    }
                    else
                    {
                        currentCheck = -1;
                    }
                    break;
                case 5: // Output
                    // Rot 0 points right
                    // Rot 90 points up
                    // Rot 180 points left
                    // Rot 270 points down

                    connects = false;

                    switch (currentRot) // Checks if the wire connects to the previous wire
                    {
                        case 0:
                            if(prevRot == 180)
                            {
                                connects = true;
                            }
                            break;
                        case 90:
                            if (prevRot == 270)
                            {
                                connects = true;
                            }
                            break;
                        case 180:
                            if (prevRot == 0)
                            {
                                connects = true;
                            }
                            break;
                        case 270:
                            if (prevRot == 90)
                            {
                                connects = true;
                            }
                            break;
                    }

                    if (connects)
                    {
                        if (!targetsFound.Contains(currentCheck)) // Only add the output wire once
                        {
                            targetsFound.Add(currentCheck);
                        }
                    }

                    currentCheck = -1;

                    break;
            }

            if(currentCheck == -1)
            {
                // Dead end has been reached
                if(targetsFound.Count == CurrentPuzzle.targets) // Check if all outputs have been reached
                {
                    result = true;
                    finished = true;
                }
                else
                {
                    if(crossRoads.Count > 0) // See if there are any crossroads we can check
                    {
                        var crossroad = crossRoads.Pop();
                        checkResult = checkNewWirePlausability(crossroad.currentCheck, crossroad.dirToCheck);

                        currentCheck = checkResult.x;
                        prevCheck = checkResult.y;
                        prevRot = checkResult.z;
                    }
                    else
                    {
                        finished = true;
                    }
                }
            }
        }

        if (result)
        {
            AS.clip = Correct;
            AS.Play();

            Time.timeScale = 1f;
            transform.GetChild(0).gameObject.SetActive(false); // Hide circuit UI once done

            PuzzleController.Powered = true;
        }
        else
        {
            AS.clip = Incorrect;
            AS.Play();
        }
    }

    private Vector3Int checkNewWirePlausability(int currentCheck, int currentDir) // Function to see if there is a wire that you can connect with
    {
        var tempCheck = currentCheck;
        var prevCheck = -1;
        var prevRot = -1;

        if (currentDir == 0) // Pointing right
        {
            tempCheck += 1;
            if (((currentCheck + 1) % CurrentPuzzle.rowLength) == 0) // Check's if this wire is on the right side of the board
            {
                currentCheck = -1;
            }
            else
            {
                prevCheck = currentCheck;
                prevRot = 0;
                currentCheck = tempCheck;
            }
        }
        else if (currentDir == 1) // Pointing up
        {
            tempCheck -= CurrentPuzzle.rowLength;
            if (currentCheck < CurrentPuzzle.rowLength) // Check's if this wire is on the top side of the board
            {
                currentCheck = -1;
            }
            else
            {
                prevCheck = currentCheck;
                prevRot = 90;
                currentCheck = tempCheck;
            }
        }
        else if (currentDir == 2) // Pointing left
        {
            tempCheck -= 1;
            if ((currentCheck % (CurrentPuzzle.rowLength)) == 0) // Check's if this wire is on the left side of the board
            {
                currentCheck = -1;
            }
            else
            {
                prevCheck = currentCheck;
                prevRot = 180;
                currentCheck = tempCheck;
            }
        }
        else if (currentDir == 3) // Pointing down
        {
            tempCheck += CurrentPuzzle.rowLength;
            if (currentCheck >= (Grid.Length - CurrentPuzzle.rowLength)) // Check's if this wire is on the bottom side of the board
            {
                currentCheck = -1;
            }
            else
            {
                prevCheck = currentCheck;
                prevRot = 270;
                currentCheck = tempCheck;
            }
        }
        return new Vector3Int(currentCheck, prevCheck, prevRot);
    }
}

[System.Serializable]
public class CircuitPuzzle
{
    [Header("0 - Straight, 1 - Angle, 2 - T, 3 - Cross, 4 - Input, 5 - Output")]
    public int[] CircuitShapes = new int[28]; // Set the circuit puzzle pieces
    public Vector3[] StartingRotations = new Vector3[28]; // Set the rotations of the circuit puzzle

    public int sourcePos; // Position of the source
    public int targets; // Amount of outputs present

    public int rowLength = 7;
}

[System.Serializable]
public class CrossRoadsSave
{
    public int currentCheck; // Saves the info to call after a deadend
    public int dirToCheck;
}