using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class TargetingUI : MonoBehaviour
{
    public TargetDirection dir;
    public Image top;
    public Image topLeft;
    public Image topRight;
    public Image bottomLeft;
    public Image bottomRight;

    public void Update()
    {
        if (dir != TargetDirection.None)
        {
            Debug.Log($"UI Direction: {dir}");

            switch (dir)
            {
                case TargetDirection.Top:
                    top.color = Color.black;
                    topLeft.color = Color.white;
                    topRight.color = Color.white;
                    bottomLeft.color = Color.white;
                    bottomRight.color = Color.white;
                    break;
                case TargetDirection.TopLeft:
                    top.color = Color.white;
                    topLeft.color = Color.black;
                    topRight.color = Color.white;
                    bottomLeft.color = Color.white;
                    bottomRight.color = Color.white;
                    break;
                case TargetDirection.TopRight:
                    top.color = Color.white;
                    topLeft.color = Color.white;
                    topRight.color = Color.black;
                    bottomLeft.color = Color.white;
                    bottomRight.color = Color.white;
                    break;
                case TargetDirection.BottomRight:
                    top.color = Color.white;
                    topLeft.color = Color.white;
                    topRight.color = Color.white;
                    bottomLeft.color = Color.black;
                    bottomRight.color = Color.white;
                    break;
                case TargetDirection.BottomLeft:
                    top.color = Color.white;
                    topLeft.color = Color.white;
                    topRight.color = Color.white;
                    bottomLeft.color = Color.white;
                    bottomRight.color = Color.black;
                    break;
            }

        }
    }

    public void Show(bool show)
    {
        gameObject.SetActive(show);
    }
}
