using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Range(1, 2)] [SerializeField] private int team; //not supposed to be changed in the inspector except for testing purposes
    [SerializeField] private PlayerCharacter playerCharacter;
    [SerializeField] private PlayerCamera playerCamera;
    [SerializeField] private PlayerInteract playerInteract;

    private InputSystem_Actions _inputActions;
    private GameManager subscribedGameManager;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();

        playerCharacter.Initialize();
        playerCamera.Initialize(playerCharacter.GetCameraTarget());
        playerInteract.Initialize();

        SubscribeToRoomLoaded();
        if (subscribedGameManager != null && subscribedGameManager.HasLoadedRoom)
        {
            OnRoomLoaded();
        }
    }

    private void OnDisable()
    {
        if (subscribedGameManager != null)
        {
            subscribedGameManager.RoomLoaded -= OnRoomLoaded;
            subscribedGameManager = null;
        }
    }

    private void SubscribeToRoomLoaded()
    {
        if (GameManager.Instance == null || subscribedGameManager == GameManager.Instance)
        {
            return;
        }

        subscribedGameManager = GameManager.Instance;
        subscribedGameManager.RoomLoaded += OnRoomLoaded;
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    void Update()
    {
        var input = _inputActions.Player1;

        // Update camera rotation based on input
        var cameraInput = new CameraInput
        {
            LookAxis = input.Look.ReadValue<Vector2>()
        };
        playerCamera.UpdateRotation(cameraInput);

        // Update character movement based on input
        var characterInput = new CharacterInput
        {
            Rotation = playerCamera.transform.rotation,
            Move = input.Move.ReadValue<Vector3>(),
            Jump = input.Jump.triggered,
            JumpSustain = input.Jump.IsPressed(),
            Crouch = input.Crouch.IsPressed() ? CrouchInput.Hold : CrouchInput.None
        };
        playerCharacter.UpdateInput(characterInput);
        playerCharacter.UpdateBody(Time.deltaTime);

        var interactInput = new InteractInput
        {
            Interact = input.Interact.triggered,
            Use = input.Use.triggered,
        };
        playerInteract.UpdateInput(interactInput);
    }

    void LateUpdate()
    {
        playerCamera.UpdatePosition(playerCharacter.GetCameraTarget());
    }

    public void OnRoomLoaded()
    {
        Respawn();
        // Additional logic for when a room is loaded can be added here
    }

    private void Respawn()
    {
        transform.position = GameManager.Instance.GetSpawnPoints(team)[0].position;
        playerCharacter.Respawn(GameManager.Instance.GetSpawnPoints(team)[0]);
    }
}
