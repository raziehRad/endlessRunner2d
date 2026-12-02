using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocalSelector : MonoBehaviour
{
    private const string LegacyKey = "localKey";
    private const string LocaleKey = "LocaleCode";
    private bool active;
    private int? requestedLocale;

    private void Start() => StartCoroutine(SetLocale());

    public void ChangeLocale(int localeId)
    {
        requestedLocale = localeId;
        if (!active && isActiveAndEnabled)
            StartCoroutine(SetLocale());
    }

    private IEnumerator SetLocale()
    {
        active = true;
        var initialization = LocalizationSettings.InitializationOperation;
        yield return initialization;
        active = false;
        if (initialization.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
            yield break;

        var locales = LocalizationSettings.AvailableLocales.Locales;
        if (locales.Count == 0)
            yield break;

        bool hadRequest = requestedLocale.HasValue;
        int index = requestedLocale ?? PlayerPrefs.GetInt(LegacyKey, 0);
        requestedLocale = null;
        if (!hadRequest)
        {
            string code = PlayerPrefs.GetString(LocaleKey, string.Empty);
            if (!string.IsNullOrEmpty(code))
            {
                index = 0;
                for (int i = 0; i < locales.Count; i++)
                {
                    if (string.Equals(locales[i].Identifier.Code, code, StringComparison.OrdinalIgnoreCase))
                    {
                        index = i;
                        break;
                    }
                }
            }
        }

        if (index < 0 || index >= locales.Count)
        {
            if (hadRequest)
                yield break;
            index = 0;
        }

        var locale = locales[index];
        LocalizationSettings.SelectedLocale = locale;
        if (PlayerPrefs.GetInt(LegacyKey, -1) != index || PlayerPrefs.GetString(LocaleKey) != locale.Identifier.Code)
        {
            PlayerPrefs.SetInt(LegacyKey, index);
            PlayerPrefs.SetString(LocaleKey, locale.Identifier.Code);
            PlayerPrefs.Save();
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        active = false;
    }
}
