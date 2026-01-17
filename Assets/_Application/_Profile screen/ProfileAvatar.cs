using System;
using UnityEngine;
using UnityEngine.UI;
using static NativeCamera;
using static NativeGallery;

public class ProfileAvatar : MonoBehaviour
{
    [SerializeField] private Image _avatarImage;
    [SerializeField] private Sprite _defaultAvatar;
    [SerializeField] private Button _cameraButton, _pickButton;

    private void Awake()
    {
        _cameraButton.onClick.AddListener(() => TakePicture(512));
        _pickButton.onClick.AddListener(() => PickImage(512));

        LoadPicture();
    }

    private void TakePicture(int maxSize)
    {
        NativeCamera.TakePicture((path) =>
        {
            Debug.Log("Image path: " + path);
            if (path != null)
            {
                // Create a Texture2D from the captured image
                Texture2D texture = NativeCamera.LoadImageAtPath(path, maxSize, false);

                if (texture == null)
                {
                    Debug.Log("Couldn't load texture from " + path);
                    return;
                }

                _avatarImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

                Canvas.ForceUpdateCanvases();

                SaveTexture(texture);
            }
        }, maxSize, true, PreferredCamera.Front);
    }

    private void PickImage(int maxSize)
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            Debug.Log("Image path: " + path);
            if (path != null)
            {
                // Create Texture from selected image
                Texture2D texture = NativeGallery.LoadImageAtPath(path, maxSize, false);
                if (texture == null)
                {
                    Debug.Log("Couldn't load texture from " + path);
                    return;
                }

                _avatarImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

                Canvas.ForceUpdateCanvases();

                SaveTexture(texture);
            }
        });
    }

    private void SaveTexture(Texture2D texture)
    {
        texture.Apply(true);

        byte[] bytes = texture.EncodeToPNG();
        string base64String = Convert.ToBase64String(bytes);
        PlayerPrefs.SetString("TextureData", base64String);
        PlayerPrefs.Save();
    }

    private void LoadPicture()
    {
        if (!PlayerPrefs.HasKey("TextureData"))
        {
            _avatarImage.sprite = _defaultAvatar;
            return;
        }
        
        string base64String = PlayerPrefs.GetString("TextureData");
        byte[] bytes = Convert.FromBase64String(base64String);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(bytes);
        _avatarImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

        Canvas.ForceUpdateCanvases();
    }
}
