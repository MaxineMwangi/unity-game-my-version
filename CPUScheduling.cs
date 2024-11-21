using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CPUScheduling : MonoBehaviour
{
    public Transform[] processPositions; // Positions for processes to "move"
    public GameObject processPrefab; // Prefab for process blocks
    public TextMeshProUGUI resultText; // UI Text to display results
    public float quantum = 1f; // Time slice for Round Robin
    public Vector2 waitingAreaPosition = new Vector2(-3, 0); // Position for waiting processes

    private List<GameObject> processes = new List<GameObject>();
    private Dictionary<GameObject, float> processBurstTimes; // Track remaining burst times

    public List<float> burstTimes = new List<float> { 2f, 3f, 5f, 4f }; // Manually set burst times
    public List<Color> processColors = new List<Color> { Color.red, Color.blue, Color.green, Color.yellow }; // Colors for processes

 

    public void SimulateFCFS()
    {
        StopAllCoroutines(); // Stop any running coroutines
        resultText.text = "Running FCFS...\n";
        ResetProcesses();
        StartCoroutine(RunFCFS());
    }

    public void SimulateRoundRobin()
    {
        StopAllCoroutines(); // Stop any running coroutines
        resultText.text = "Running Round Robin...\n";
        ResetProcesses();
        InitializeBurstTimes(); // Set up burst times for Round Robin
        StartCoroutine(RunRoundRobin());
    }

    private void ResetProcesses()
    {
        // Clear existing processes and reinstantiate them
        foreach (var process in processes)
        {
            Destroy(process);
        }
        processes.Clear();

        processBurstTimes = new Dictionary<GameObject, float>(); // Initialize dictionary

        // Ensure enough burst times and colors for all processes
        while (burstTimes.Count < processPositions.Length)
            burstTimes.Add(1f); // Default burst time if not provided
        while (processColors.Count < processPositions.Length)
            processColors.Add(Color.white); // Default color if not provided

        for (int i = 0; i < processPositions.Length; i++)
        {
            // Instantiate process at the specified position
            GameObject process = Instantiate(processPrefab, processPositions[i].position, Quaternion.identity);
            process.name = $"P{i + 1}"; // Assign a unique name, e.g., P1, P2

            // Assign burst time from predefined list
            float burstTime = burstTimes[i];
            processBurstTimes[process] = burstTime;

            // Set up process label
            var label = process.GetComponentInChildren<TextMeshPro>();
            if (label != null)
                label.text = $"{process.name}\n{burstTime:F1}s"; // Display name and burst time

            // Assign a unique color
            var renderer = process.GetComponentInChildren<Renderer>(); // Replace with SpriteRenderer for 2D
            if (renderer != null)
                renderer.material.color = processColors[i]; // Set color from list

            // Add the process to the list
            processes.Add(process);
        }
    }

    private void InitializeBurstTimes()
    {
        // Initialize burst times for each process
        for (int i = 0; i < processes.Count; i++)
        {
            float burstTime = burstTimes[i];
            processBurstTimes[processes[i]] = burstTime;

            // Update label to display burst time
            var label = processes[i].GetComponentInChildren<TextMeshPro>();
            if (label != null)
                label.text = $"{processes[i].name}\n{burstTime:F1}s";
        }
    }

    IEnumerator RunFCFS()
    {
        float currentTime = 0f;
        for (int i = 0; i < processes.Count; i++)
        {
            GameObject process = processes[i];
            float burstTime = processBurstTimes[process];

            // Calculate waiting time for the current process
            float waitingTime = currentTime;

            // Update current time as the process finishes execution
            currentTime += burstTime;

            // Animate the process moving to the CPU position
            yield return AnimateProcess(process, new Vector2(0, -2)); // Move to CPU position

            // Update results
            resultText.text += $"{process.name}: Waiting Time = {waitingTime:F1}, Turnaround Time = {currentTime:F1}\n";

            // Simulate completion by destroying the process
            Destroy(process);
            yield return new WaitForSeconds(1f); // Delay before the next process
        }
    }


 IEnumerator RunRoundRobin()
{
    Queue<GameObject> processQueue = new Queue<GameObject>(processes);
    float currentTime = 0f;

    // Track original burst times to calculate waiting time later
    Dictionary<GameObject, float> originalBurstTimes = new Dictionary<GameObject, float>();
    foreach (var process in processes)
    {
        originalBurstTimes[process] = processBurstTimes[process];
    }

    while (processQueue.Count > 0)
    {
        GameObject process = processQueue.Dequeue();

        // Animate the process moving to the CPU position
        yield return AnimateProcess(process, new Vector2(0, -2)); // CPU position

        // Process for a time quantum
        float remainingBurstTime = processBurstTimes[process];
        float timeProcessed = Mathf.Min(quantum, remainingBurstTime); // Process either quantum or remaining burst time
        currentTime += timeProcessed;
        processBurstTimes[process] -= timeProcessed; // Decrease the remaining burst time

        // Update process label
        var label = process.GetComponentInChildren<TextMeshPro>();
        if (label != null)
            label.text = $"{process.name}\n{processBurstTimes[process]:F1}s";

        if (processBurstTimes[process] > 0)
        {
            // Move process to waiting area before re-queuing
            yield return AnimateProcess(process, waitingAreaPosition);
            processQueue.Enqueue(process);
        }
        else
        {
            // Process is complete
            float turnaroundTime = currentTime; // Since arrival time = 0
            float waitingTime = turnaroundTime - originalBurstTimes[process];

            // Display turnaround time and waiting time
            resultText.text += $"{process.name}: Waiting Time = {waitingTime:F1}, Turnaround Time = {turnaroundTime:F1}\n";

            // Simulate completion by destroying the process
            Destroy(process);
        }

        yield return new WaitForSeconds(1f); // Delay before next process
    }
}


    IEnumerator AnimateProcess(GameObject process, Vector2 targetPosition)
    {
        while (Vector2.Distance(process.transform.position, targetPosition) > 0.01f)
        {
            process.transform.position = Vector2.MoveTowards(process.transform.position, targetPosition, 2f * Time.deltaTime);
            yield return null;
        }
    }
}
