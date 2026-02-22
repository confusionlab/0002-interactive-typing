using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TextSpawnerWithSpring : MonoBehaviour
{
    [Header("Text Settings")]
    public GameObject alphabetPrefab;
    public float maxWidth = 10f;
    public float lineHeight = 1.5f;
    public float spaceWidth = 0.5f;
    public float characterSpacing = 0.1f;

    [Header("Cursor Settings")]
    public GameObject cursorPrefab; // Assign a prefab with "|" character
    public float blinkInterval = 0.5f;

    [Header("Spring Joint Settings")]
    public float jointDistance = 0.1f;
    public float dampingRatio = 0.5f;
    public float frequency = 1f;
    public bool jointCollision = true;

    private struct CharacterInfo
    {
        public GameObject gameObject;
        public float width;
        public bool isNewline;
        public bool isSpace;
    }

    private List<CharacterInfo> characters = new List<CharacterInfo>();
    private Stack<Vector2> cursorPositionHistory = new Stack<Vector2>();
    private Vector2 currentCursorPosition;
    private float defaultSpaceWidth;
    private GameObject cursorObject;
    private Coroutine blinkCoroutine;
    private GameObject lastWordCharacter = null; // Tracks the last character in the current word

    void Start()
    {
        currentCursorPosition = transform.position;
        InitializeSpaceWidth();
        CreateCursor();
    }

    void Update()
    {
        ProcessInput();
        UpdateCursorPosition();
    }

    void OnDestroy()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);
    }

    private void CreateCursor()
    {
        if (cursorPrefab != null)
        {
            cursorObject = Instantiate(cursorPrefab, transform);
            cursorObject.transform.position = currentCursorPosition;
            blinkCoroutine = StartCoroutine(BlinkCursor());
        }
    }

    private IEnumerator BlinkCursor()
    {
        while (true)
        {
            if (cursorObject != null)
                cursorObject.SetActive(!cursorObject.activeSelf);
            yield return new WaitForSeconds(blinkInterval);
        }
    }

    private void UpdateCursorPosition()
    {
        if (cursorObject != null)
        {
            cursorObject.transform.position = new Vector3(
                currentCursorPosition.x,
                currentCursorPosition.y,
                transform.position.z
            );
        }
    }

    private void InitializeSpaceWidth()
    {
        GameObject tempChar = Instantiate(alphabetPrefab);
        TextMeshPro tmp = tempChar.GetComponent<TextMeshPro>();
        tmp.text = " ";
        tmp.ForceMeshUpdate(true, true);
        defaultSpaceWidth = tmp.GetRenderedValues(false).x;
        Destroy(tempChar);
    }

    private void ProcessInput()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b')
                HandleBackspace();
            else if (c == '\n' || c == '\r')
                HandleNewline();
            else
                SpawnCharacter(c);
        }
    }

    private void HandleBackspace()
    {
        if (characters.Count == 0) return;

        CharacterInfo lastChar = characters[^1];
        characters.RemoveAt(characters.Count - 1);

        bool wasWordCharacter = !lastChar.isSpace && !lastChar.isNewline;

        if (lastChar.isNewline)
        {
            currentCursorPosition = cursorPositionHistory.Pop();
        }
        else
        {
            if (lastChar.gameObject != null)
                Destroy(lastChar.gameObject);
            currentCursorPosition = cursorPositionHistory.Pop();
        }

        // Update lastWordCharacter if we deleted a word character
        if (wasWordCharacter)
        {
            lastWordCharacter = null;
            for (int i = characters.Count - 1; i >= 0; i--)
            {
                CharacterInfo ci = characters[i];
                if (!ci.isSpace && !ci.isNewline)
                {
                    if (ci.gameObject != null)
                    {
                        lastWordCharacter = ci.gameObject;
                    }
                    break;
                }
                else if (ci.isSpace)
                {
                    break;
                }
            }
        }
    }

    private void HandleNewline()
    {
        cursorPositionHistory.Push(currentCursorPosition);
        characters.Add(new CharacterInfo { isNewline = true });
        currentCursorPosition = new Vector2(transform.position.x, currentCursorPosition.y - lineHeight);
        lastWordCharacter = null; // Reset word connection on newline
    }

    private void SpawnCharacter(char c)
    {
        bool isSpace = c == ' ';
        GameObject newChar = null;
        float charWidth = 0f;

        if (!isSpace)
        {
            newChar = Instantiate(alphabetPrefab, transform);
            TextMeshPro tmp = newChar.GetComponent<TextMeshPro>();
            tmp.text = c.ToString();

            // Force mesh update so that TMP's text info is up-to-date.
            tmp.ForceMeshUpdate(true, true);

            // Add and configure Rigidbody2D
            Rigidbody2D rb = newChar.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = newChar.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0;
                rb.linearDamping = 1;
                rb.angularDamping = 0.5f;
            }

            // Calculate tight bounds from the character's vertices.
            TMP_TextInfo textInfo = tmp.textInfo;
            if (textInfo.characterCount > 0)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[0];
                Vector3 bl = charInfo.bottomLeft;
                Vector3 tl = charInfo.topLeft;
                Vector3 tr = charInfo.topRight;
                Vector3 br = charInfo.bottomRight;
                float minX = Mathf.Min(bl.x, tl.x, tr.x, br.x);
                float maxX = Mathf.Max(bl.x, tl.x, tr.x, br.x);
                float minY = Mathf.Min(bl.y, tl.y, tr.y, br.y);
                float maxY = Mathf.Max(bl.y, tl.y, tr.y, br.y);
                Vector2 size = new Vector2(maxX - minX, maxY - minY);
                Vector2 center = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
                charWidth = size.x + characterSpacing;

                // Remove any existing collider.
                BoxCollider2D existingCollider = newChar.GetComponent<BoxCollider2D>();
                if (existingCollider != null)
                    Destroy(existingCollider);

                // Add a new BoxCollider2D that tightly wraps the rendered text.
                BoxCollider2D boxCollider = newChar.AddComponent<BoxCollider2D>();
                boxCollider.size = size;
                boxCollider.offset = center;
            }

            // Add Spring Joint if needed
            if (lastWordCharacter != null)
            {
                SpringJoint2D joint = newChar.AddComponent<SpringJoint2D>();
                joint.connectedBody = lastWordCharacter.GetComponent<Rigidbody2D>();
                joint.autoConfigureDistance = false;
                joint.distance = jointDistance;
                joint.dampingRatio = dampingRatio;
                joint.frequency = frequency;
                joint.enableCollision = jointCollision;
            }

            lastWordCharacter = newChar;
        }
        else
        {
            charWidth = Mathf.Max(spaceWidth, defaultSpaceWidth) + characterSpacing;
            lastWordCharacter = null; // Reset word connection on space
        }

        // Horizontal wrapping: move to a new line if necessary.
        if (currentCursorPosition.x + charWidth > transform.position.x + maxWidth)
        {
            currentCursorPosition = new Vector2(
                transform.position.x,
                currentCursorPosition.y - lineHeight
            );
        }

        // Position the character (if it's not a space).
        if (!isSpace && newChar != null)
        {
            newChar.transform.position = new Vector3(
                currentCursorPosition.x,
                currentCursorPosition.y,
                transform.position.z
            );
        }

        // Record the current cursor position before advancing.
        cursorPositionHistory.Push(currentCursorPosition);
        currentCursorPosition += new Vector2(charWidth, 0);

        characters.Add(new CharacterInfo
        {
            gameObject = newChar,
            width = charWidth,
            isNewline = false,
            isSpace = isSpace
        });
    }
}