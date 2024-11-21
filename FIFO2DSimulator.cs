using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class PageReplacementSimulator : MonoBehaviour
{
    public int numFrames = 3;

    public int[] pageStream = { 3, 2, 1, 3, 4, 1, 6, 2, 4, 3, 4, 2, 1, 4, 5, 2, 1, 3, 4 };

    public GameObject framePrefab;

    public Transform framesParent;

    public Button startButton;

    public TMP_InputField inputField;

    public TextMeshProUGUI hitCountText;

    public TextMeshProUGUI missCountText;

    public TextMeshProUGUI[] pageTexts; // This should be used for displaying pages

    private List<int> frames;
    private int hitCount = 0;
    private int missCount = 0;
    private Queue<int> entryOrderQueue = new Queue<int>();

    void Start()
    {
        // Initialize pageTexts based on the children of framesParent
        int numFrames = framesParent.childCount;
        pageTexts = new TextMeshProUGUI[numFrames];

        for (int i = 0; i < numFrames; i++)
        {
            pageTexts[i] = framesParent.GetChild(i).GetComponentInChildren<TextMeshProUGUI>();
        }

        // Add listener to start button
        startButton.onClick.AddListener(RunSimulation);
    }

    public void RunSimulation()
    {
        frames = new List<int>();

        foreach (TextMeshProUGUI pageText in pageTexts)
        {
            pageText.text = ""; // Clear previous text
        }

        // Reset hit/miss counts
        hitCount = 0;
        missCount = 0;
        hitCountText.text = "Hits: 0";
        missCountText.text = "Misses: 0";

        // Start the FIFO coroutine
        StartCoroutine(SimulateFIFO());
    }

    private IEnumerator SimulateFIFO()
    {
        // Clear the queue and the frames list
        entryOrderQueue.Clear();
        frames.Clear();

        // Parse the input field to get the page stream (if you want to use input)
        string inputText = inputField.text;
        int[] newPageStream = ParsePageStream(inputText);

        // Ensure the new page stream is not empty
        if (newPageStream.Length == 0)
        {
            yield break; // Exit if there's no page stream
        }

        // Process each page in the newPageStream
        foreach (int page in newPageStream)
        {
            if (!frames.Contains(page)) // Page miss
            {
                missCount++;
                missCountText.text = "Misses: " + missCount;

                if (frames.Count == numFrames) // If frames are full
                {
                    // Dequeue the oldest page from the entry order queue
                    int oldestPage = entryOrderQueue.Dequeue();

                    // Find the index of the oldest page in the frames list
                    int oldestPageIndex = frames.IndexOf(oldestPage);

                    // Replace the oldest page with the new page
                    if (oldestPageIndex != -1) // Ensure the index is valid
                    {
                        frames[oldestPageIndex] = page; // Replace the page in frames
                        pageTexts[oldestPageIndex].text = page.ToString(); // Update the text
                    }
                }
                else
                {
                    // Add the new page to the frames
                    frames.Add(page);

                    // Update the frame text for the newly added page
                    int lastPageIndex = frames.Count - 1;
                    if (lastPageIndex < pageTexts.Length) // Ensure the index is within bounds
                    {
                        pageTexts[lastPageIndex].text = page.ToString();
                    }
                }

                // Enqueue the new page for future reference
                entryOrderQueue.Enqueue(page);
            }
            else // Page hit
            {
                hitCount++;
                hitCountText.text = "Hits: " + hitCount;
            }

            yield return new WaitForSeconds(1f); // Adjust timing as needed
        }
    }

    private int[] ParsePageStream(string input)
    {
        // Split the input string by commas or spaces
        string[] numbers = input.Split(new char[] { ',', ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
        int[] result = new int[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            result[i] = int.Parse(numbers[i]);
        }
        return result;
    }
}