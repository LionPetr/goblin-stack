using UnityEngine;

/*
 * RecipeData class responsible for providing information 
 * - what each machine should take as input and what output to provide
 * - can be later expanded to add multiple inputs/outputs and processing times etc.
 * 1/14/2026
 */

[CreateAssetMenu(fileName = "New Recipe", menuName = "Game/Recipe Data")]
public class ProcessingRecipe : ScriptableObject
{
    public Resource input;
    public GameObject output; 
}
