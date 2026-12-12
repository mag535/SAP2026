using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace Carp {
    public class PlayerInteract : MonoBehaviour
    {
        [SerializeField]
        private bool interactionsAreEnabled = false;
        [SerializeField]
        private GameObject engagedGO;

        private PlayerState playerStateManager;
        private PlayerInput playerInput;

        void Awake() {
            EvtSystem.EventDispatcher.AddListener<RequestItemUse>(UseItem);
            EvtSystem.EventDispatcher.AddListener<DialogueEnd>(HandleDialogueEnd);
            EvtSystem.EventDispatcher.AddListener<ContinueResult>(HandleContinueResult);
            EvtSystem.EventDispatcher.AddListener<SetActionMap>(HandleSetActionMap);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerStateManager = GetComponent<PlayerState>();
            playerInput = GetComponent<PlayerInput>();
            foreach(Transform childTransform in gameObject.transform) {
            }
        }

        void HandleSetActionMap(SetActionMap evt) {
            playerInput.SwitchCurrentActionMap(evt.actionMap);
            /*
            if (evt.actionMap == "UI") {
                playerInput.enabled = false;
            } else if (evt.actionMap == "Game") {
                playerInput.enabled = true;
            }
            */
        }

        // Triggers when the player walks close enough to an interactable game
        // object that it is inside the InteractionEnableRadius.
        public void EnableInteraction(GameObject detectedGO) {
            interactionsAreEnabled = true;
            engagedGO = detectedGO;
            //Debug.Log($"Interactions Enabled by [{detectedGO.name}]");
        }

        // Triggers when the player walks far enough away from the engagedGO
        // that it is no longer within the InteractionCancelRadius.
        public void CancelInteraction() {
            if (engagedGO == null) { return; }
            //Debug.Log($"Cancelling interactions with [{engagedGO.name}]");

            Cancel();
            interactionsAreEnabled = false;
        }

        private void Cancel() {
            if (playerStateManager.GetCurrentState() == PlayerStates.DIALOGUE) {
                ConversationManager.Instance.EndConversation();
            }else if (playerStateManager.GetCurrentState() == PlayerStates.DESCRIPTION) {
                EvtSystem.EventDispatcher.Raise<RequestCloseDisplayInspected>(
                        new RequestCloseDisplayInspected {});
            }
            //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.GAME);
            EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                    RequestSetPlayerState { state = PlayerStates.GAME });
            engagedGO = null;
        }

        public void Interact(InputAction.CallbackContext context) {
            if (!interactionsAreEnabled) { return; }

            if (context.canceled) {
                if (playerStateManager.GetCurrentState() == PlayerStates.GAME) {
                    CallInteraction();
                }else if (playerStateManager.GetCurrentState() == PlayerStates.DIALOGUE) {
                    /*
                    bool success = ConversationManager.Instance.ContinueConversation();
                    if (!success) {
                        //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.GAME);
                        EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                                RequestSetPlayerState { state = PlayerStates.GAME });
                    }
                    */
                    EvtSystem.EventDispatcher.Raise<RequestSkipTWEffectConversation>(
                            new RequestSkipTWEffectConversation {});
                }else if (playerStateManager.GetCurrentState() == PlayerStates.DESCRIPTION) {
                    EvtSystem.EventDispatcher.Raise<RequestCloseDisplayInspected>(
                            new RequestCloseDisplayInspected {});
                    //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.GAME);
                    EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                            RequestSetPlayerState { state = PlayerStates.GAME });
                }
            }
        }

        private void HandleContinueResult(ContinueResult evt) {
            if (!evt.result) {
                EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                        RequestSetPlayerState { state = PlayerStates.GAME });
            }
        }

        private void CallInteraction() {
            GameObject tempGO = engagedGO;
            if (tempGO.GetComponent<Interactable>() == null) {
                return;
            }

            
            if (tempGO.GetComponent<Pickup>() != null) {
                engagedGO = null;
                interactionsAreEnabled = false;
            }
            
            // Conversation Starters go to DIALOGUE state
            if (tempGO.GetComponent<ConversationStarter>() != null) {
                //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.DIALOGUE);
                EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                        RequestSetPlayerState { state = PlayerStates.DIALOGUE });
            // Doors go to ROOMTRANSITION state if unlocked, DESCRIPTION otherwise
            } else if (tempGO.GetComponent<Door>() != null) {
                Door targetDoor = tempGO.GetComponent<Door>();
                if (targetDoor.isLocked) {
                    //playerStateManager.ChangeCurrentState(PlayerState
                    //        .PlayerStates.DESCRIPTION);
                    EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                            RequestSetPlayerState { state = PlayerStates.DESCRIPTION });
                } else {
                    //playerStateManager.ChangeCurrentState(PlayerState
                    //        .PlayerStates.ROOMTRANSITION);
                    EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                            RequestSetPlayerState { state = PlayerStates.ROOMTRANSITION });
                }
            // Inspectables, Openables, Trader go to DESCRIPTION state
            } else if (tempGO.GetComponent<Inspectable>() != null) {
                //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.DESCRIPTION);
                EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                        RequestSetPlayerState { state = PlayerStates.DESCRIPTION });
            }
            // All others stay in GAME state

            Interactable[] scripts = tempGO.GetComponents<Interactable>();
            foreach (Interactable script in scripts) {
                script.Interact();
            }
            return;
        }

        public void UseItem(RequestItemUse evt) {
            if (engagedGO == null) { return; }

            bool success = engagedGO.GetComponent<Interactable>()
                .HandleItemUse(evt.item);
            if (!success) { 
                EvtSystem.EventDispatcher.Raise<PlayPredeterminedSound>( new
                        PlayPredeterminedSound { preSound = PredeterminedSounds.ERROR });
                return; 
            }

            if (playerStateManager.GetCurrentState() == PlayerStates.GAME &&
                    engagedGO.GetComponent<ConversationStarter>() != null) {
                //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.DIALOGUE);
                EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                        RequestSetPlayerState { state = PlayerStates.DIALOGUE });
            }

            if ((evt.item.name == "Coin" && engagedGO.name == "Ox Man") ||
                    (evt.item.name == "JadeToken" && engagedGO.name == "TokenSlot") ||
                    (evt.item.name == "GildedKey" && engagedGO.name == "PalaceDoor") ||
                    (evt.item.name == "Buddha Statue" && engagedGO.name == "Dog Priest")) {
                EvtSystem.EventDispatcher.Raise<RequestRemoveItem>( new
                        RequestRemoveItem { item = evt.item });
            }
        }

        void HandleDialogueEnd(DialogueEnd _) {
            //playerStateManager.ChangeCurrentState(PlayerState.PlayerStates.GAME);
            EvtSystem.EventDispatcher.Raise<RequestSetPlayerState>( new
                    RequestSetPlayerState { state = PlayerStates.GAME });
        }

        void OnDestroy() {
            EvtSystem.EventDispatcher.RemoveListener<RequestItemUse>(UseItem);
            EvtSystem.EventDispatcher.RemoveListener<DialogueEnd>(HandleDialogueEnd);
            EvtSystem.EventDispatcher.RemoveListener<ContinueResult>(HandleContinueResult);
            EvtSystem.EventDispatcher.RemoveListener<SetActionMap>(HandleSetActionMap);
        }
    }
}
