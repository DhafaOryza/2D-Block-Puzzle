using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ImageProfile : MonoBehaviour
{
    public Image userProfileImage;

    [System.Obsolete]
    void Start()
    {
        StartCoroutine(LoadUserImage());
    }

    [System.Obsolete]
    private IEnumerator LoadUserImage()
    {
        if (Social.localUser.image == null)
        {
            Debug.Log("User profile image not available");
            yield break;
        }

        // Convert Texture2D to Sprite
        Texture2D profileTexture = Social.localUser.image as Texture2D;
        if (profileTexture != null)
        {
            Sprite profileSprite = Sprite.Create(profileTexture, new Rect(0, 0, profileTexture.width, profileTexture.height), Vector2.one * 0.5f);
            userProfileImage.sprite = profileSprite;
        }
        else
        {
            Debug.LogError("Failed to convert profile image to Texture2D");
        }
    }
}
