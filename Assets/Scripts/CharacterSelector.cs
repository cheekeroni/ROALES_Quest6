using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    [SerializeField] private GameObject[] characters;
    [SerializeField] private GameObject enemies;
    [SerializeField] private GameObject characterSelectUI;

    private Vector3 spawnPosition = new Vector3(0f, 3f, 0f);

    public void SelectFire(int index)
    {
        Instantiate(characters[0], spawnPosition, Quaternion.identity);
        enemies.SetActive(true);
        characterSelectUI.SetActive(false);
    }

    public void SelectGrass(int index)
    {
        Instantiate(characters[1], spawnPosition, Quaternion.identity);
        enemies.SetActive(true);
        characterSelectUI.SetActive(false);
    }

    public void SelectWater(int index)
    {
        Instantiate(characters[2], spawnPosition, Quaternion.identity);
        enemies.SetActive(true);
        characterSelectUI.SetActive(false);
    }
}