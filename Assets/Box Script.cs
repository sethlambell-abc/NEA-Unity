using System.Collections.Generic;
using UnityEngine;

public class BoxScript: MonoBehaviour
{
    [Header("Box Contents")]
    public List<GameObject> applesInsideBox = new List<GameObject>(); 

    public bool IsEmpty => applesInsideBox.Count == 0; // This means that 'IsEmpty' is true, when the amount of apples in the box is 0

    public void ontoShelf(Shelf shelf)
    {
        if (shelf == null) // If the shelf doesnt exist, nothing happens. This then presents an error into the console saying that the error happens because no shelf is found, making it easier for me to debug
        {
            Debug.LogWarning("No shelf"); // the actual comment that appears in teh console
            return;
        }

        List<GameObject> movedApples = new List<GameObject>(); // list of apples moved 

        foreach (GameObject apple in applesInsideBox) // The section of code repeats for however many apples are present in the box
        {
            if (apple == null) // if the apple doesnt exist, carry on
                continue;

            bool placed = shelf.TryPlaceItem(apple);

            if (placed)
            {
                movedApples.Add(apple); // Adds an apple to the list of moved apples 
            }
            else
            {
                Debug.Log("Shelf full"); // the message that shows in the unity console 
                break;
            }
        }

        foreach (var a in movedApples)
            applesInsideBox.Remove(a); // for however many apples were moved onto the shelf, remove that amount from the apples in the box. This stops an infinite amount of apples existing, as without this, apples could continuously be added to the shelf without taking into account the ones that have already been moved.

        if (IsEmpty)
        {
            Debug.Log("Box empty"); 
        }
    }
}