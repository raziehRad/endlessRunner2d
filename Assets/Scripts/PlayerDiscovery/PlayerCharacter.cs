using System;
using System.Collections.Generic;
    using UnityEngine;
   
// Manages the player's selected character
    public class PlayerCharacter : MonoBehaviour
    {
        [SerializeField] private List<CharacterData> characters;
         private SpriteRenderer _spriteRenderer;
         private Animator animator;
         public List<CharacterData> Characters => characters;

         private void OnEnable()
         {
             GameEvents.OnSetCharacter += ApplyCharacter;
             GameEvents.OnGetCharacter += GetCharacters;
         }
         private void OnDisable()
         {
             GameEvents.OnSetCharacter -= ApplyCharacter;
             GameEvents.OnGetCharacter -= GetCharacters;
         }
         private void Awake()
        {
            animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
         private IReadOnlyList<CharacterData> GetCharacters()
         {
             return characters;
         }
        private void Start() => ApplyCharacter();

        private void ApplyCharacter()
        {
            if (characters == null || characters.Count == 0)
                return;

            int characterIndex = SaveManager.LoadCharacter();
            if (characterIndex < 0 || characterIndex >= characters.Count)
                characterIndex = 0;
            var data = characters[characterIndex];
            if (data == null)
                return;
            _spriteRenderer.sprite = data.IdleSprite;
            animator.runtimeAnimatorController = data.animator;
            transform.localScale = Vector3.one * data.scale;
        }
    }
