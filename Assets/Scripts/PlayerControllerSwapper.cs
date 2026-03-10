using UnityEngine;

public class PlayerControllerSwapper : MonoBehaviour
{
    private PlayerController _playerController;

    private HarderPlayerController _harderPlayerController;

    public bool Harder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerController = gameObject.GetComponent<PlayerController>();
        _harderPlayerController = gameObject.GetComponent<HarderPlayerController>();
        _harderPlayerController.enabled = true;
        _playerController.enabled = true;
        
    }

    void SwitchPlayerController()
    {
        if (Harder)
        {
            Harder = false;
            _harderPlayerController.enabled = false;
            _playerController.enabled = true;
        }
        else
        {
            Harder = true;
            _harderPlayerController.enabled = true;
            _playerController.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            SwitchPlayerController();
        }
    }
}
