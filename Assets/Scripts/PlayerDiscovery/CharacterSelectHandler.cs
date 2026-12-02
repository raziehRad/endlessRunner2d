using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Handles character selection and character preview
public class CharacterSelectHandler : MonoBehaviour
{
    [SerializeField] private Image characterImage;
    private IReadOnlyList<CharacterData> _characters;
    private int characterIndex;
    private void OnEnable()
    {
        _characters = GameEvents.OnGetCharacter?.Invoke();
        characterIndex = SaveManager.LoadCharacter();
        WrapIndex();
        RefreshCharacter();
    }

    public void CliCkRightButton()
    {
        characterIndex++;
        WrapIndex();
        RefreshCharacter();
    }

    public void CliCkLeftButton()
    {
        characterIndex--;
        WrapIndex();
        RefreshCharacter();
    }
    // Keep the character index within the available range
    private void WrapIndex()
    {
        if (_characters == null || _characters.Count == 0)
        {
            characterIndex = 0;
            return;
        }

        if (characterIndex >= _characters.Count)
            characterIndex = 0;

        if (characterIndex < 0)
            characterIndex = _characters.Count - 1;
    }
    public void SelectCharacter()
    {
        if (_characters == null || _characters.Count == 0 || _characters[characterIndex] == null)
            return;

        SaveManager.SaveCharacter(characterIndex);
        GameEvents.OnSetCharacter?.Invoke();
        gameObject.SetActive(false);
    }
    private void RefreshCharacter()
    {
        if (_characters != null && _characters.Count > 0 && _characters[characterIndex] != null)
            characterImage.sprite = _characters[characterIndex].IdleSprite;
    }
}
