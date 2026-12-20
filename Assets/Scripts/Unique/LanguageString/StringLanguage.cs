using UnityEngine;

public enum Language
{
    Spanish,
    English,
    French,
    German
}

[System.Serializable]
public class StringLanguage
{
    public string esp;
    public string eng;


    public string Get(Language currentLang)
    {
        switch (currentLang)
        {
            case Language.Spanish:
                return esp;
                case Language.English: return eng;
                default: return null;
        }
    }
}
