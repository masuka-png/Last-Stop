using UnityEngine;

public class Lineup : MonoBehaviour
{

    public GameObject Player;
    public GameObject Camera;
    public GameObject ExistingUI;
    public GameObject LineupUI;
    public GameObject Sprites;
    public GameObject StartLineupUI;

    private bool playerInRange;

    void Start()
    {
        LineupUI.SetActive(false);
        StartLineupUI.SetActive(false);

    }



    void OnTriggerEnter(Collider other)
    {
        if (!other.transform.IsChildOf(Player.transform)) return;

        playerInRange = true;
        StartLineupUI.SetActive(true);

    }

    void OnTriggerExit(Collider other)
    {
        if (!other.transform.IsChildOf(Player.transform)) return;

        playerInRange = false;
        StartLineupUI.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange || !Input.GetKeyDown(KeyCode.E)) return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        playerInRange = false;
        StartLineupUI.SetActive(false);
        Player.SetActive(false);
        Camera.SetActive(true);
        ExistingUI.SetActive(false);
        LineupUI.SetActive(true);
        Sprites.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}