using FarmGame2D.Art;
using FarmGame2D.Core;
using FarmGame2D.Farming;
using FarmGame2D.Interactions;
using FarmGame2D.World;
using UnityEngine;

namespace FarmGame2D.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class PrototypePlayerController : MonoBehaviour
    {
        private readonly Collider2D[] interactionResults = new Collider2D[12];
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private HeldItemPresenter heldItemPresenter;
        private Vector2 moveInput;
        private CharacterChoice displayedChoice;
        private int displayedRow = -1;
        private int displayedFrame = -1;
        private int facingRow = 3;

        public bool IsMining { get; private set; }
        public string NearbyPrompt { get; private set; }
        public string VisibleNearbyPrompt => NearbyPrompt;
        public HeldItemPresenter HeldItemPresenter => heldItemPresenter;
        internal FarmTouchControls TouchControls { get; } = new();

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var playerCollider = GetComponent<BoxCollider2D>();
            playerCollider.size = new Vector2(0.5f, 0.32f);
            playerCollider.offset = new Vector2(0f, 0.14f);
            spriteRenderer = GetComponent<SpriteRenderer>();
            gameObject.AddComponent<WorldDepthSorter>().Configure(4);
            heldItemPresenter = gameObject.AddComponent<HeldItemPresenter>();
            transform.localScale = Vector3.one;
        }

        private void Start()
        {
            GameSession.Instance?.RegisterPlayer(transform);
            UpdateCharacterVisual(true);
        }

        private void Update()
        {
            var session = GameSession.Instance;
            if (session == null || session.Data.characterChoice == CharacterChoice.None)
            {
                TouchControls.Read(false);
                moveInput = Vector2.zero;
                heldItemPresenter.Present(FarmTool.Hoe, facingRow, false, false);
                return;
            }

            var modalOpen = session.InventoryOpen || session.PhoneOpen || session.ShopOpen
                || session.QuestBoardOpen || session.SellBoxOpen || session.TurnipMarketOpen
                || session.BedroomChestOpen || session.OpenFacility != FarmFacility.None
                || NpcInteractionOverlay.IsOpen || SleepTransitionOverlay.IsPlaying;
            TouchControls.Read(!modalOpen && !IsMining && !FishingRhythmOverlay.IsPlaying && !DogBondCelebration.IsPlaying,
                CanUseTouchTool(session));
            if (IsMining) return;

            if (TouchControls.BagPressed) session.ToggleInventory();
            if (modalOpen || TouchControls.BagPressed)
            {
                moveInput = Vector2.zero;
                UpdateCharacterVisual(false);
                UpdateHeldItem();
                NearbyPrompt = string.Empty;
                return;
            }

            moveInput = TouchControls.Movement != Vector2.zero ? TouchControls.Movement : ReadMovementInput();
            UpdateFacingDirection();
            UpdateCharacterVisual(false);
            UpdateHeldItem();
            UpdateNearbyInteraction();
            if (Input.GetKeyDown(KeyCode.E) || TouchControls.InteractPressed)
            {
                InteractWithNearest();
            }

            var toolPressed = Input.GetKeyDown(KeyCode.Space) || TouchControls.ToolPressed;
            if (toolPressed && session.SelectedDecoration.HasValue)
            {
                FindAnyObjectByType<TownDecorationField>()?.TryPlace(GetToolTarget());
            }
            else if (toolPressed && session.SelectedTool == FarmTool.Hoe)
            {
                FindAnyObjectByType<FreeformFarmField>()?.TryTill(GetToolTarget());
            }
        }

        private void FixedUpdate()
        {
            body.MovePosition(body.position + (moveInput * PlayerMotionPresentation.MoveSpeed * Time.fixedDeltaTime));
        }

        internal static bool CanUseTouchTool(GameSession session) =>
            session.SelectedDecoration.HasValue || session.SelectedTool == FarmTool.Hoe;

        private static Vector2 ReadMovementInput()
        {
            var horizontal = Input.GetAxisRaw("Horizontal");
            var vertical = Input.GetAxisRaw("Vertical");

            if (Mathf.Approximately(horizontal, 0f))
            {
                horizontal = GetKeyboardAxis(KeyCode.A, KeyCode.D, KeyCode.LeftArrow, KeyCode.RightArrow);
            }

            if (Mathf.Approximately(vertical, 0f))
            {
                vertical = GetKeyboardAxis(KeyCode.S, KeyCode.W, KeyCode.DownArrow, KeyCode.UpArrow);
            }

            return Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }

        private static float GetKeyboardAxis(KeyCode negative, KeyCode positive, KeyCode alternateNegative, KeyCode alternatePositive)
        {
            if (Input.GetKey(negative) || Input.GetKey(alternateNegative))
            {
                return -1f;
            }

            return Input.GetKey(positive) || Input.GetKey(alternatePositive) ? 1f : 0f;
        }

        private void UpdateFacingDirection()
        {
            facingRow = PlayerMotionPresentation.GetFacingRow(moveInput, facingRow);
        }

        private void UpdateCharacterVisual(bool force)
        {
            var choice = GameSession.Instance?.Data.characterChoice ?? CharacterChoice.None;
            spriteRenderer.enabled = choice != CharacterChoice.None;
            if (choice == CharacterChoice.None)
            {
                return;
            }

            var frame = PlayerMotionPresentation.GetAnimationFrame(Time.time, moveInput.sqrMagnitude > 0.01f);
            if (!force && displayedChoice == choice && displayedRow == facingRow && displayedFrame == frame)
            {
                return;
            }

            var artSprite = GameArtCatalog.GetPlayerSprite(choice, facingRow, frame);
            if (artSprite == null)
            {
                return;
            }

            spriteRenderer.sprite = artSprite;
            spriteRenderer.color = Color.white;
            displayedChoice = choice;
            displayedRow = facingRow;
            displayedFrame = frame;
        }

        private void UpdateNearbyInteraction()
        {
            var nearest = FindNearestInteractable();
            var nextPrompt = nearest == null ? string.Empty : $"E: {nearest.Prompt}";
            if (nextPrompt == NearbyPrompt)
            {
                return;
            }

            NearbyPrompt = nextPrompt;
        }

        private void UpdateHeldItem()
        {
            var session = GameSession.Instance;
            var available = !session.SelectedDecoration.HasValue && (session.SelectedTool != FarmTool.Seeds
                || session.Data.inventory.Count(session.SelectedSeed) > 0);
            heldItemPresenter.Present(session.SelectedTool, facingRow, moveInput.sqrMagnitude > 0.01f, available);
        }

        internal void BeginMining(Vector2 target)
        {
            IsMining = true;
            moveInput = Vector2.zero;
            NearbyPrompt = string.Empty;
            facingRow = PlayerMotionPresentation.GetFacingRow(target - (Vector2)transform.position, facingRow);
            UpdateCharacterVisual(true);
        }

        internal void PresentMiningSwing(Vector2 target, float pullback, FarmTool tool = FarmTool.Pickaxe)
        {
            heldItemPresenter.PresentMining(facingRow, target, pullback, tool);
        }

        internal Vector3 PresentFishingCast(Vector2 target, float pullback)
        {
            return heldItemPresenter.PresentFishingCast(facingRow, target, pullback);
        }

        internal void EndMining()
        {
            IsMining = false;
            if (GameSession.Instance != null) UpdateHeldItem();
        }

        private void InteractWithNearest()
        {
            var interactable = FindNearestInteractable();
            if (interactable != null)
            {
                interactable.Interact(this);
                return;
            }

            if (!GameSession.Instance.SelectedDecoration.HasValue && GameSession.Instance.SelectedTool == FarmTool.Hoe)
            {
                FindAnyObjectByType<FreeformFarmField>()?.TryTill(GetToolTarget());
            }
        }

        public bool TryInteractWithClickedNpc(Vector2 screenPosition)
        {
            var worldCamera = Camera.main;
            if (worldCamera == null || !worldCamera.pixelRect.Contains(screenPosition))
            {
                return false;
            }

            var point = worldCamera.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, -worldCamera.transform.position.z));
            DialogueInteractable clickedNpc = null;
            var frontOrder = int.MinValue;
            var nearestDistance = float.PositiveInfinity;
            foreach (var npc in FindObjectsByType<DialogueInteractable>())
            {
                var renderer = npc.GetComponent<SpriteRenderer>();
                if (!npc.isActiveAndEnabled || renderer == null || !renderer.enabled)
                {
                    continue;
                }

                var bounds = renderer.bounds;
                if (!bounds.Contains(new Vector3(point.x, point.y, bounds.center.z)))
                {
                    continue;
                }

                var distance = Vector2.SqrMagnitude(bounds.center - point);
                if (renderer.sortingOrder < frontOrder || (renderer.sortingOrder == frontOrder && distance >= nearestDistance))
                {
                    continue;
                }

                clickedNpc = npc;
                frontOrder = renderer.sortingOrder;
                nearestDistance = distance;
            }

            if (clickedNpc == null)
            {
                return false;
            }

            moveInput = Vector2.zero;
            clickedNpc.Interact(this);
            return true;
        }

        internal Vector2 GetToolTarget()
        {
            var direction = facingRow switch
            {
                0 => Vector2.up,
                1 => Vector2.right,
                2 => Vector2.left,
                _ => Vector2.down
            };
            return (Vector2)transform.position + (direction * 1.05f);
        }

        public void Teleport(Vector2 destination)
        {
            moveInput = Vector2.zero;
            body.position = destination;
            transform.position = destination;
            NearbyPrompt = string.Empty;
        }

        private InteractableBehaviour FindNearestInteractable()
        {
            var count = Physics2D.OverlapCircleNonAlloc(transform.position, 1.35f, interactionResults);
            InteractableBehaviour nearest = null;
            var nearestDistance = float.MaxValue;

            for (var index = 0; index < count; index++)
            {
                var candidate = interactionResults[index].GetComponent<InteractableBehaviour>();
                if (candidate == null)
                {
                    continue;
                }

                var distance = Vector2.SqrMagnitude(candidate.transform.position - transform.position);
                if (nearest != null)
                {
                    var candidateIsDog = candidate is DogInteractable;
                    var nearestIsDog = nearest is DogInteractable;
                    if (candidateIsDog && !nearestIsDog) continue;
                    if (candidateIsDog == nearestIsDog && distance >= nearestDistance) continue;
                }

                nearest = candidate;
                nearestDistance = distance;
            }

            return nearest;
        }
    }
}
