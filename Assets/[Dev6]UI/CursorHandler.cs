using UnityEngine;
using System.ComponentModel;
using UnityEngine.InputSystem;

namespace Mesocyclone
{
    // handles custom cursor stuff
    [EditorBrowsable(EditorBrowsableState.Never)] // don't show in IntelliSense
    public sealed class CursorHandler : MonoBehaviour
    {
        public static CursorHandler instance { get; private set; }

        [HideInInspector]
        public Texture2D cursorTexture;

        [HideInInspector]
        public string cursorPath;

        private void Awake()
        {
            if (instance == null)
            {
                DontDestroyOnLoad(gameObject);
                instance = this;
                cursorPath = DefaultCursorPath();
                cursorTexture = Resources.Load<Texture2D>(cursorPath);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            instance = this;

            if (cursorTexture != null)
            {
                Cursor.SetCursor(cursorTexture, Vector2.zero, CursorMode.Auto);
                print("Cursor applies succsessfully!");
            }
            else
            {
                UnityEngine.Debug.LogWarning(
                    $"Failed to set cursor!\n" +
                    $"{nameof(cursorTexture)} ({cursorPath}) is null"
                );
            }
        }

        private void OnDisable()
        {
            if (instance == this)
            {
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                instance = null;
            }
        }

        private string DefaultCursorPath()
        {
            return "Cursor/cursor";
        }
    }
}