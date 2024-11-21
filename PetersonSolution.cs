using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PetersonSolution : MonoBehaviour
{
    // Array to keep track of each process's interest in entering the critical section
    private bool[] flag = new bool[3];
    // Array to control the turn for each process
    private int[] turn = new int[3];

    // Critical section durations
    private float[] criticalSectionDurations = { 6f, 5f, 4f };

    // References to buttons
    [SerializeField] private Button startProcess1Button;
    [SerializeField] private Button startProcess2Button;
    [SerializeField] private Button startProcess3Button;

    // References to text elements for displaying process states
    [SerializeField] private Text process1StatusText;
    [SerializeField] private Text process2StatusText;
    [SerializeField] private Text process3StatusText;

    // Tracking process state (0 - Idle, 1 - Waiting, 2 - Critical)
    private int[] processState = new int[3];

    // Start Process 1's attempt to enter the critical section
    public void StartProcess1()
    {
        StartCoroutine(ProcessRoutine(0));
    }

    // Start Process 2's attempt to enter the critical section
    public void StartProcess2()
    {
        StartCoroutine(ProcessRoutine(1));
    }

    // Start Process 3's attempt to enter the critical section
    public void StartProcess3()
    {
        StartCoroutine(ProcessRoutine(2));
    }

    // Coroutine for managing critical section access
    private IEnumerator ProcessRoutine(int processID)
    {
        int other1 = (processID + 1) % 3;  // Identify the next process
        int other2 = (processID + 2) % 3;  // Identify the third process

        // Ensure only one process can be in the "waiting" state at a time
        while (processState[other1] == 1 || processState[other2] == 1)
        {
            yield return null; // Keep waiting until it's this process's turn
        }

        // Mark current process as waiting
        processState[processID] = 1;  // Set process state to waiting
        UpdateProcessStatus(processID, Color.yellow, "Waiting");

        flag[processID] = true;  // Set current process's interest to enter critical section
        turn[processID] = other1; // Set the turn for the other process

        // Wait until both other processes are not interested or it's this process's turn
        while ((flag[other1] || flag[other2]) && (turn[other1] == processID || turn[other2] == processID))
        {
            yield return null; // Keep waiting until it's this process's turn
        }

        // Entering critical section
        Debug.Log("Process " + processID + " in Critical Section");
        processState[processID] = 2; // Set process state to critical
        UpdateProcessStatus(processID, Color.red, "In Critical Section");

        // Simulate critical section work with a delay
        yield return new WaitForSeconds(criticalSectionDurations[processID]);

        // Leaving critical section
        Debug.Log("Process " + processID + " leaving Critical Section");
        processState[processID] = 0; // Set process state to idle
        UpdateProcessStatus(processID, Color.blue, "Idle");

        // Indicate process has left the critical section
        flag[processID] = false;

        // Update turn to allow the next process to enter
        turn[processID] = (processID + 1) % 3; // Set turn to the next process
    }

    // Method to update the button color and process status text based on process state
    private void UpdateProcessStatus(int processID, Color color, string status)
    {
        // Update the button's color and text based on which process
        if (processID == 0)
        {
            startProcess1Button.image.color = color;
            process1StatusText.text = "Process 1: " + status;  // Update text for Process 1
        }
        else if (processID == 1)
        {
            startProcess2Button.image.color = color;
            process2StatusText.text = "Process 2: " + status;  // Update text for Process 2
        }
        else
        {
            startProcess3Button.image.color = color;
            process3StatusText.text = "Process 3: " + status;  // Update text for Process 3
        }
    }
}