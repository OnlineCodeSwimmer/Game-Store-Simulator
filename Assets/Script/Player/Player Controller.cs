using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;


public class PlayerController : MonoBehaviour
{
    //Enum
    private enum PlayerMode
    {
        Normal,
        Building,
        UsingComputer
    }

    private PlayerMode mode;


    //InputSystem Varible
    private Vector2 inputDirection;
    private Vector2 lookInput;

    //Move Varible
    [Header("Move Parameter")]
    public float moveSpeed = 5f;
    public float jumpforce = 40f;
    public float minCameraRotation = -80f;
    public float maxCameraRotation = 80f;
    public float mouseSensitivity = 0.2f;
    private float playerRotation;
    private float cameraRotation;


    //Interaction Varible
    public float interativeRange = 3f;
    private Ray interactiveRayPoint;

    //Throw Parameter
    private float throwForce = 10f;

    //Hold Obstacle detection
    [Header("Hold Obstacle detection")]
    public LayerMask holdObstacleMask;
    public float holdCheckRadius = 0.3f;
    public float holdWallOffset = 0.05f;
    private Vector3 originalHoldPosition;

    //Component
    public Camera playerCamera;
    public Transform holdPoint;
    private Rigidbody rb;

    //GameObject
    private GameObject pickItem;


    //Layer
    private LayerMask itemLayer;
    private LayerMask shelfLayer;

    //Pick Item Varible
    private Vector3 pickedItemWorldScale;


    //Item Move Animation Varible
    [Header("Item Move Parameter")]
    public float itemMoveDuration = 0.3f;
    private bool itemIsMove;

    //Facility Move Variable
    [Header("Facility Move Parameter")]
    public float facilityFollowDistance = 3f;// How many meters in front of the player the facility is kept
    public float floorCheckDistance = 10f; //// Distance for downward detection
    public float facilityRotateSpeed = 90f;

    private Facility movingFacility;
    private Vector3 originalFacilityPosition;
    private Quaternion originalFacilityRotation;
    private float facilityRotateInput;
    private FacilityCardboardBox heldFacilityBox;
    private bool wasInBuildMode;

    private LayerMask facilityLayer;
    private LayerMask planeLayer;

    [Header("Facility Recycling")]
    public GameObject facilityBoxPrefab;

    //Character
    [Header("Character")]
    public float money=10000f;


    //Computer Interaction Varible
    [Header("Computer Interaction")]
    public float computerCameraMoveDuration = 0.3f;
    private Computer currentComputer;
    private Vector3 cameraOriginalLocalPosition;
    private Quaternion cameraOriginalLocalRotation;
    private bool computerCameraIsMoving;
    private LayerMask computerLayer;

    //Respawn Related
    private Vector3 spawnPosition;
    private float spawnYaw;
    private float spawnPitch;

    //Build Mode Hint Variable
    [Header("Build Mode Hint")]
    public GameObject viewCenterPoint;
    public TMP_Text buildModeHint;
    public float hintDuration = 2f;
    private Coroutine hintCoroutine;

    //Test
    private bool openCursor;

    //Event
    public static event System.Action FacilityCountChanged;

    private void Awake()
    {
        //Get Component
        rb = GetComponent<Rigidbody>();

        //Get Layer
        itemLayer = LayerMask.GetMask("Item");
        shelfLayer = LayerMask.GetMask("Shelf");
        facilityLayer = LayerMask.GetMask("Facility");
        planeLayer = LayerMask.GetMask("Floor");
        computerLayer = LayerMask.GetMask("Computer");
    }

    private void Start()
    {
        //Used in player rotation
        playerRotation = transform.eulerAngles.y;
        cameraRotation = playerCamera.transform.localEulerAngles.x;

        //Used in HoldPoint Fixing 
        originalHoldPosition = holdPoint.localPosition;

        //Used in Respawn
        spawnPosition = rb.position;
        spawnYaw = playerRotation;
        spawnPitch = Mathf.DeltaAngle(0f, cameraRotation);

        buildModeHint.gameObject.SetActive(false);
        HideCursor();
    }



    private void OnEnable()
    {
        InputSubscribe();
        InputManager.instance.inputSystem.Player.Enable();
    }

    private void OnDisable()
    {
        InputUnsubscribe();
        InputManager.instance.inputSystem.Player.Disable();
    }

    private void Update()
    {
        if (mode == PlayerMode.UsingComputer)
        {
            return;
        }

        InputCheck();
        Look();
        GenerateRay();
        DisaplayBoxImformation();


        if (mode == PlayerMode.Building && movingFacility != null)
        {
            RotateFacility();
            MoveFacility();
        }



        //Test
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (openCursor == false)
            {
                openCursor = true;
                ShowCursor();
            }
            else
            {
                openCursor = false;
                HideCursor();
            }
        }
    }

    private void FixedUpdate()
    {
        Move();

    }


    private void LateUpdate()
    {
        UpdateHoldPositio();
    }

    //Action Area
    private void Move()
    {
        Vector3 moveDirection = inputDirection.x * transform.right + inputDirection.y * transform.forward;
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);
    }



    private void Jump(InputAction.CallbackContext context)
    {
        //Avoid Jumping is not restricted
        if (rb.linearVelocity.y > 0.1f) return;
        Bounds bounds = GetComponent<CapsuleCollider>().bounds;
        Vector3 rayStart = new Vector3(bounds.center.x, bounds.min.y + 0.05f, bounds.center.z);

        if (!Physics.Raycast(rayStart, Vector3.down, 0.15f, planeLayer, QueryTriggerInteraction.Ignore)) return;

        rb.AddForce(transform.up * jumpforce, ForceMode.Impulse);
    }

    private void Look()
    {
        playerRotation += lookInput.x * mouseSensitivity;
        transform.rotation = Quaternion.Euler(0f, playerRotation, 0f);

        cameraRotation -= lookInput.y * mouseSensitivity;
        cameraRotation = Mathf.Clamp(cameraRotation, minCameraRotation, maxCameraRotation);
        playerCamera.transform.localRotation = Quaternion.Euler(cameraRotation, 0f, 0f);
    }

    private void DisaplayBoxImformation()
    {
        if (Physics.Raycast(interactiveRayPoint, out RaycastHit boxHit, interativeRange, itemLayer))
        {
            if (boxHit.transform.TryGetComponent<StockCardboardBox>(out StockCardboardBox stockBox))
            {
                Vector3 appearPosition = stockBox.transform.position + Vector3.up * 1;
                CardboardBoxImformation boxImformation = GameManager.instance.boxInformationHUD.GetComponent<CardboardBoxImformation>();
                boxImformation.Show(stockBox.stockData, stockBox.currentAmount, appearPosition);
            }

            if (boxHit.transform.TryGetComponent<FacilityCardboardBox>(out FacilityCardboardBox facilityBox))
            {
                Vector3 appearPosition = facilityBox.transform.position + Vector3.up * 1;
                CardboardBoxImformation boxImformation = GameManager.instance.boxInformationHUD.GetComponent<CardboardBoxImformation>();
                boxImformation.Show(facilityBox.facilityData, 1, appearPosition);
            }
        }
        else
        {
            GameManager.instance.boxInformationHUD.gameObject.SetActive(false);
        }
    }

    private void LeftButtonPress(InputAction.CallbackContext context)
    {
        if (itemIsMove) return;

        if (mode == PlayerMode.Building)
        {
            if (movingFacility != null)
            {
                if (movingFacility.canPlace)
                {
                    movingFacility.CheckPlacement(heldFacilityBox);
                }

                if (!movingFacility.canPlace)
                {
                    movingFacility.RefreshGhostMaterial();
                    ShowBuildModeHint("Can't Place Here");
                    return;
                }

                movingFacility.SetGhost(false);

                //Determine whether it is box placement
                if (heldFacilityBox != null)
                {
                    FacilityCountChanged?.Invoke();
                }

                movingFacility = null;
                OpenViewPoint(true);

                //Use in facility cardboard stockBox
                if (heldFacilityBox != null)
                {
                    GameObject facilityBox = heldFacilityBox.gameObject;

                    SetItemPhysics(facilityBox, false);
                    heldFacilityBox.OpenBox(false);
                    pickItem = null;
                    heldFacilityBox = null;

                    PoolManager.instance.Recycle(facilityBox);



                    RestorePlayerMode();
                }
                return;
            }

            TryInteractWithFacility();
            return;
        }


        if (pickItem == null)
        {
            if (TryUseComputer()) return;
            if (TryScanCheckoutItem()) return;

            PickUp();
        }
        else
        {
            PlaceItem();
        }


    }


    //Action(item)
    private void PickUp()
    {
        if (itemIsMove)
        {
            return;
        }

        if (Physics.Raycast(interactiveRayPoint, out RaycastHit itemHit, interativeRange, itemLayer))
        {
            PickUp(itemHit);
        }
    }

    private void PickUp(RaycastHit itemHit)
    {
        pickItem = itemHit.collider.gameObject;
        pickedItemWorldScale = pickItem.transform.lossyScale;

        ShelfSpace shelfSpace = pickItem.GetComponentInParent<ShelfSpace>(); //Check if the item is on the shelf

        if (shelfSpace != null)
        {
            shelfSpace.RemoveStock();
        }

        Rigidbody pickItemRb = pickItem.GetComponent<Rigidbody>();

        if (!pickItemRb.isKinematic)
        {
            pickItemRb.linearVelocity = Vector3.zero;
        }

        SetItemPhysics(pickItem, true);
        StartCoroutine(ItemMoveTarget(pickItem, holdPoint, false));
        itemHit.collider.isTrigger = false;

        //CardBoard Box Part
        if (pickItem.TryGetComponent(out FacilityCardboardBox facilityBox))
        {
            wasInBuildMode = mode == PlayerMode.Building;
            heldFacilityBox = facilityBox;
            GameObject facilityObject = PoolManager.instance.Get(heldFacilityBox.facilityData.prefab);
            facilityObject.transform.SetParent(null);
            facilityObject.transform.rotation = heldFacilityBox.facilityData.prefab.transform.rotation;

            movingFacility = facilityObject.GetComponent<Facility>();
            movingFacility.SetGhost(true);

            if (!wasInBuildMode)
            {
                mode = PlayerMode.Building;
                ShowBuildModeHint("Entered Build Mode");
            }

            facilityBox.OpenBox(true);
            OpenViewPoint(false);
            return;
        }

        if (pickItem.TryGetComponent(out StockCardboardBox box))
        {
            box.OpenBox(true);
            box.isHeld = true;
        }
    }

    private void RightButtonPress(InputAction.CallbackContext context)
    {
        if (itemIsMove)
        {
            return;
        }

        if (mode == PlayerMode.Building && movingFacility != null && heldFacilityBox == null)
        {
            if (TryPackFacility())
            {
                PutDown(context);
            }

            return;
        }

        if (mode == PlayerMode.Normal)
        {
            if (TryReturnStockToBox())
            {
                return;
            }
        }

        PutDown(context);
    }

    private void PutDown(InputAction.CallbackContext context)
    {
        if (itemIsMove) return;
        if (pickItem == null) return;

        pickItem.transform.SetParent(null);
        pickItem.transform.localScale = pickedItemWorldScale;

        //CardBoard Box Part
        if (pickItem.TryGetComponent(out StockCardboardBox stockBox))
        {
            stockBox.OpenBox(false);
            stockBox.isHeld = false;

            if (stockBox.currentAmount <= 0)
            {
                SetItemPhysics(pickItem, false);
                PoolManager.instance.Recycle(pickItem);
                pickItem = null;
                return;
            }

        }

        if (pickItem.TryGetComponent(out FacilityCardboardBox facilityBox))
        {
            facilityBox.OpenBox(false);
        }


        if (heldFacilityBox != null)
        {
            movingFacility.SetGhost(false);
            PoolManager.instance.Recycle(movingFacility.gameObject);
            movingFacility = null;

            heldFacilityBox = null;
            RestorePlayerMode();
            OpenViewPoint(true);
        }




        SetItemPhysics(pickItem, false);
        pickItem = null;

    }


    private void Throw(InputAction.CallbackContext context)
    {
        if (itemIsMove) return;
        if (pickItem == null) return;

        Rigidbody pickItemRb = pickItem.GetComponent<Rigidbody>();
        PutDown(context);

        pickItemRb.AddForce(playerCamera.transform.forward * throwForce, ForceMode.Impulse);
    }

    private void PlaceItem()
    {
        if (itemIsMove) return;


        if (Physics.Raycast(interactiveRayPoint, out RaycastHit itemHit, interativeRange, shelfLayer))
        {
            ShelfSpace shelfSpace = itemHit.transform.GetComponent<ShelfSpace>();
            Transform targetPoint;
            Collider pickItemCollider = pickItem.GetComponent<Collider>();


            //CardBoard Box Part
            if (pickItem.TryGetComponent<StockCardboardBox>(out StockCardboardBox cardboardBox))
            {
                if (cardboardBox.currentAmount <= 0) return;

                targetPoint = shelfSpace.TryPlaceStock(cardboardBox.stockData);

                if (targetPoint == null) return;

                GameObject stock = cardboardBox.TakeOneStock();
                stock.GetComponent<Collider>().isTrigger = true;
                stock.GetComponent<Rigidbody>().isKinematic = true;
                StartCoroutine(ItemMoveTarget(stock, targetPoint, false));
                return;
            }

            //Individual items Part 
            StockData stockBasicData = pickItem.GetComponent<Stock>().stockBasicData;
            targetPoint = shelfSpace.TryPlaceStock(stockBasicData);


            if (targetPoint != null)
            {
                pickItemCollider.isTrigger = true;
                StartCoroutine(ItemMoveTarget(pickItem, targetPoint, true));
            }
        }
    }


    //Prevent items from clipping through the hand when held
    private void UpdateHoldPositio()
    {
        if (pickItem == null)
        {
            holdPoint.localPosition = originalHoldPosition;
            return;
        }

        Vector3 cameraPositon = playerCamera.transform.position;
        Vector3 holdPointPositionW = holdPoint.parent.TransformPoint(originalHoldPosition);
        Vector3 offset = holdPointPositionW - cameraPositon;

        float distance = offset.magnitude;
        Vector3 direction = offset.normalized;



        if (Physics.SphereCast
            (
            cameraPositon,
            holdCheckRadius,
            direction,
            out RaycastHit hit,
            distance,
            holdObstacleMask,
            QueryTriggerInteraction.Ignore
            )
            )
        {
            distance = Mathf.Max(0f, hit.distance - holdWallOffset);
        }


        holdPoint.position = cameraPositon + direction * distance;
    }

    //Action(Facility)
    private bool TryPackFacility()
    {
        if (!movingFacility.CanPack())
        {
            if (movingFacility is Shelf)
            {
                ShowBuildModeHint("Remove Items First");
            }
            else if (movingFacility is Arcade)
            {
                ShowBuildModeHint("Arcade Is In Use");
            }

            return false;
        }

        CreateHeldFacilityBox(movingFacility.facilityData);
        movingFacility.SetGhost(false);
        PoolManager.instance.Recycle(movingFacility.gameObject);
        movingFacility = null;
        FacilityCountChanged?.Invoke();
        OpenViewPoint(true);
        return true;
    }

    private void TryInteractWithFacility()
    {
        if (!Physics.Raycast(interactiveRayPoint, out RaycastHit hit, interativeRange, facilityLayer | itemLayer))
        {
            return;
        }

        if (hit.collider.TryGetComponent<FacilityCardboardBox>(out _))
        {
            PickUp(hit);
            return;
        }

        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Item"))
        {
            return;
        }

        Facility facility = hit.collider.GetComponentInParent<Facility>();
        if (facility == null)
        {
            return;
        }

        movingFacility = facility;
        originalFacilityPosition = movingFacility.transform.position;
        originalFacilityRotation = movingFacility.transform.rotation;
        OpenViewPoint(false);
        movingFacility.SetGhost(true);
    }

    private void MoveFacility()
    {
        Vector3 viewDirection = playerCamera.transform.forward;
        viewDirection.y = 0f;
        viewDirection.Normalize();
        Vector3 targetPosition = playerCamera.transform.position + viewDirection * facilityFollowDistance;

        if (Physics.Raycast(targetPosition, Vector3.down, out RaycastHit floorHit, floorCheckDistance, planeLayer))
        {
            movingFacility.MoveTo(floorHit.point);
            movingFacility.CheckPlacement(heldFacilityBox);
        }
        else
        {
            movingFacility.canPlace = false;
        }

        movingFacility.RefreshGhostMaterial();
    }


    private void CancelMoveFacility()
    {
        movingFacility.transform.SetPositionAndRotation(originalFacilityPosition, originalFacilityRotation);
        movingFacility.SetGhost(false);
        movingFacility = null;
        OpenViewPoint(true);
    }

    private void RestorePlayerMode()
    {
        if (!wasInBuildMode)
        {
            mode = PlayerMode.Normal;
            ShowBuildModeHint("Exited Build Mode");
        }

        wasInBuildMode = false;
    }

    public void SetFacilityMoveMode(InputAction.CallbackContext context)
    {


        if (mode == PlayerMode.Building)
        {

            if (heldFacilityBox != null)
            {
                if (itemIsMove)
                {
                    return;
                }

                wasInBuildMode = false;
                PutDown(context);
                return;
            }

            mode = PlayerMode.Normal;
            if (movingFacility != null)
            {
                CancelMoveFacility();
            }

            ShowBuildModeHint("Exited Build Mode");

        }
        else
        {
            mode = PlayerMode.Building;
            ShowBuildModeHint("Entered Build Mode");
        }



        if (pickItem != null && !itemIsMove)
        {
            PutDown(context);
        }
    }


    private void ShowBuildModeHint(string message)
    {
        if (hintCoroutine != null)
        {
            StopCoroutine(hintCoroutine);
        }

        buildModeHint.text = message;
        buildModeHint.gameObject.SetActive(true);
        hintCoroutine = StartCoroutine(HideBuildModeHint());
    }

    private void RotateFacility()
    {
        float rotateAngle = facilityRotateInput * facilityRotateSpeed * Time.deltaTime;

        movingFacility.Rotate(rotateAngle);
    }



    //Action(Check Stock)
    private bool TryScanCheckoutItem()
    {
        if (!Physics.Raycast(interactiveRayPoint, out RaycastHit checkoutHit, interativeRange, itemLayer)) return false;

        Stock checkoutStock = checkoutHit.collider.GetComponentInParent<Stock>();

        if (checkoutStock == null) return false;

        bool handledByCheckout = GameManager.instance.checkOut.TryMoveToScannedArea(checkoutStock.gameObject);

        return handledByCheckout;
    }

    //Time Related
    private void EndDay(InputAction.CallbackContext context)
    {
        TimeManager.instance.StartNextDay();
    }

    


    //Input System Area
    private void InputCheck()
    {
        inputDirection =InputManager.instance.moveInput;

        lookInput =InputManager.instance.lookInput;

        facilityRotateInput =InputManager.instance.facilityRotateInput;
    }


    private void InputSubscribe()
    {
        InputManager.instance.inputSystem.Player.Jump.started += Jump;
        InputManager.instance.inputSystem.Player.LeftButtonPress.started += LeftButtonPress;
        InputManager.instance.inputSystem.Player.RightButtonPress.started += RightButtonPress;
        InputManager.instance.inputSystem.Player.Throw.started += Throw;
        InputManager.instance.inputSystem.Player.SwitchMode.started += SetFacilityMoveMode;
        InputManager.instance.inputSystem.UI.Cancel.started += ExitComputer;
        InputManager.instance.inputSystem.Player.EndDay.started += EndDay;
    }

    private void InputUnsubscribe()
    {
        InputManager.instance.inputSystem.Player.Jump.started -= Jump;
        InputManager.instance.inputSystem.Player.LeftButtonPress.started -= LeftButtonPress;
        InputManager.instance.inputSystem.Player.RightButtonPress.started -= RightButtonPress;
        InputManager.instance.inputSystem.Player.Throw.started -= Throw;
        InputManager.instance.inputSystem.Player.SwitchMode.started -= SetFacilityMoveMode;
        InputManager.instance.inputSystem.UI.Cancel.started -= ExitComputer;
        InputManager.instance.inputSystem.Player.EndDay.started -= EndDay;

    }

    //Retrieve Items Related
    private void CreateHeldFacilityBox(FacilityData facilityData)
    {
        pickItem = PoolManager.instance.Get(facilityBoxPrefab);
        pickItem.transform.SetParent(null);
        pickItem.transform.localScale = facilityBoxPrefab.transform.localScale;
        pickedItemWorldScale = pickItem.transform.lossyScale;

        FacilityCardboardBox box = pickItem.GetComponent<FacilityCardboardBox>();
        box.facilityData = facilityData;

        SetItemPhysics(pickItem, true);
        pickItem.transform.SetParent(holdPoint);
        pickItem.transform.localPosition = Vector3.zero;
        pickItem.transform.localRotation = Quaternion.identity;
    }

    private void CreateHeldStockBox(StockData stockData)
    {
        pickItem = PoolManager.instance.Get(stockData.boxPrefab);

        pickedItemWorldScale = pickItem.transform.lossyScale;

        StockCardboardBox box = pickItem.GetComponent<StockCardboardBox>();

        box.InitializeEmptyBox(stockData);

        SetItemPhysics(pickItem, true);

        pickItem.transform.SetParent(holdPoint);
        pickItem.transform.localPosition = Vector3.zero;
        pickItem.transform.localRotation = Quaternion.identity;

        box.OpenBoxImmediately();
        box.isHeld = true;
    }

    private bool TryReturnStockToBox()
    {
        if (!Physics.Raycast(interactiveRayPoint, out RaycastHit hit, interativeRange, itemLayer))
        {
            return false;
        }

        if (!hit.collider.TryGetComponent<Stock>(out Stock stock))
        {
            return false;
        }

        ShelfSpace shelfSpace = stock.GetComponentInParent<ShelfSpace>();

        if (shelfSpace == null)
        {
            return false;
        }

        if (pickItem == null)
        {
            CreateHeldStockBox(stock.stockBasicData);
        }

        if (!pickItem.TryGetComponent<StockCardboardBox>(out StockCardboardBox box))
        {
            return false;
        }

        if (!box.CanReturnStock(stock.stockBasicData))
        {
            return true;
        }

        Transform targetPoint = box.GetEmptyPoint();

        if (targetPoint == null)
        {
            return true;
        }

        shelfSpace.RemoveStock();
        StartCoroutine(ReturnStockToBox(stock.gameObject, targetPoint, box));

        return true;
    }


    //Frequently Used Function
    private void OpenViewPoint(bool needOpen)
    {
        viewCenterPoint.SetActive(needOpen);
    }

    private void SetItemPhysics(GameObject item, bool needOpen)
    {
        Collider pickItemCollider = item.GetComponent<Collider>();
        Collider playerCollider = gameObject.GetComponent<Collider>();
        Physics.IgnoreCollision(pickItemCollider, playerCollider, needOpen);
        item.GetComponent<Rigidbody>().isKinematic = needOpen;

    }

    public void ShowCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void HideCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    //Computer Area
    private bool TryUseComputer()
    {
        if (!Physics.Raycast( interactiveRayPoint,out RaycastHit computerHit, interativeRange,  computerLayer))
        {
            return false;
        }

        Computer computer = computerHit.collider  .GetComponentInParent<Computer>();

        EnterComputer(computer);

        return true;
    }

    private void EnterComputer(Computer computer)
    {
        if (computerCameraIsMoving) return;

        InputManager.instance.inputSystem.Player.Disable();
        InputManager.instance.inputSystem.UI.Enable();

        currentComputer = computer;

        cameraOriginalLocalPosition = playerCamera.transform.localPosition;
        cameraOriginalLocalRotation = playerCamera.transform.localRotation;

        mode = PlayerMode.UsingComputer;

        inputDirection = Vector2.zero;
        lookInput = Vector2.zero;
        rb.linearVelocity = new Vector3( 0f, rb.linearVelocity.y,0f);

        OpenViewPoint(false);

        GameManager.instance .boxInformationHUD .gameObject .SetActive(false);

        ShowCursor();

        StartCoroutine(MoveCameraToComputer());
    }


    private void ExitComputer(InputAction.CallbackContext context)
    {
        if (computerCameraIsMoving) return;

        HideCursor();

        StartCoroutine(MoveCameraBack());
    }

    //Respawn Related
    public void ResetToSpawn()
    {
        inputDirection = Vector2.zero;
        lookInput = Vector2.zero;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = spawnPosition;
        rb.rotation = Quaternion.Euler(0f, spawnYaw, 0f);

        playerRotation = spawnYaw;
        cameraRotation = spawnPitch;
        playerCamera.transform.localRotation = Quaternion.Euler(spawnPitch, 0f, 0f);
    }


    //IE
    private IEnumerator ItemMoveTarget(GameObject item, Transform target, bool clearPickItemAfterMove)
    {
        float elapsedTime = 0f;
        itemIsMove = true;


        //Prevent the card holder from deforming after being placed on the shelf
        if (item.TryGetComponent<Stock>(out Stock stock))
        {
            item.transform.SetParent(null, true);
            item.transform.localScale = stock.stockBasicData.prefab.transform.localScale;
        }

        while (elapsedTime < itemMoveDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / itemMoveDuration);
            item.transform.position = Vector3.Lerp(item.transform.position, target.position, progress);
            item.transform.rotation = Quaternion.Slerp(item.transform.rotation, target.rotation, progress);
            yield return null;
        }

        item.transform.SetParent(target);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;


        //Settlement
        if (clearPickItemAfterMove)
        {
            pickItem = null;
        }

        itemIsMove = false;
    }

    private IEnumerator ReturnStockToBox(GameObject stock, Transform targetPoint, StockCardboardBox box)
    {
        stock.GetComponent<Rigidbody>().isKinematic = true;
        stock.GetComponent<Collider>().isTrigger = true;

        yield return ItemMoveTarget(stock, targetPoint, false);

        box.currentAmount++;
    }

    private IEnumerator MoveCameraToComputer()
    {
        computerCameraIsMoving = true;


        Vector3 startPosition = playerCamera.transform.position;
        Vector3 targetPosition = currentComputer.cameraViewPoint.position;

        Quaternion startRotation = playerCamera.transform.rotation;
        Quaternion targetRotation = currentComputer.cameraViewPoint.rotation;

        float elapsedTime = 0f;

        while (elapsedTime < computerCameraMoveDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / computerCameraMoveDuration);

            playerCamera.transform.position = Vector3.Lerp(startPosition, targetPosition, progress);
            playerCamera.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, progress);

            yield return null;
        }

        playerCamera.transform.position = targetPosition;
        playerCamera.transform.rotation = targetRotation;
        computerCameraIsMoving = false;
    }

    private IEnumerator MoveCameraBack()
    {
        computerCameraIsMoving = true;

        Vector3 startPosition =playerCamera.transform.localPosition;
        Quaternion startRotation =playerCamera.transform.localRotation;

        float elapsedTime = 0f;

        while (elapsedTime <computerCameraMoveDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress =Mathf.Clamp01( elapsedTime/computerCameraMoveDuration);

            playerCamera.transform.localPosition = Vector3.Lerp( startPosition,cameraOriginalLocalPosition,progress);
            playerCamera.transform.localRotation =Quaternion.Slerp( startRotation,cameraOriginalLocalRotation,progress );

            yield return null;
        }

        playerCamera.transform.localPosition =cameraOriginalLocalPosition;

        playerCamera.transform.localRotation =cameraOriginalLocalRotation;

        currentComputer = null;

        mode = PlayerMode.Normal;

        InputManager.instance.inputSystem.UI.Disable();
        InputManager.instance.inputSystem.Player.Enable();

        OpenViewPoint(true);

        computerCameraIsMoving = false;
    }

    private IEnumerator HideBuildModeHint()
    {
        yield return new WaitForSecondsRealtime(hintDuration);

        buildModeHint.gameObject.SetActive(false);
        hintCoroutine = null;
    }


    //Ray
    private void GenerateRay()
    {
        interactiveRayPoint = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
    }

    //Fixing



}
