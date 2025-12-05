using UnityEngine;
using System.Collections;
using TMPro;

public class NPC_Talk : MonoBehaviour
{
    [Header("Dialogue")]
    public DialogueSO dialogueSo;
    
    [Header("Prompt Settings")]
    public string message = "Clique para interagir";
    public float promptHeight = -0.5f; // NEGATIVO = abaixo do personagem
    public float interactionRange = 2f;
    
    // Componentes
    private GameObject _promptObject;
    private TextMeshPro _textMesh;
    private bool _playerInRange;
    private CircleCollider2D _interactionCollider;

    private void Start()
    {
        SetupInteractionCollider();
        CreateGroundPrompt();
    }

    private void SetupInteractionCollider()
    {
        _interactionCollider = GetComponent<CircleCollider2D>();
        if (_interactionCollider == null)
            _interactionCollider = gameObject.AddComponent<CircleCollider2D>();
        
        _interactionCollider.isTrigger = true;
        _interactionCollider.radius = interactionRange;
    }

    private void CreateGroundPrompt()
    {
        // Destruir anterior
        if (_promptObject != null)
            Destroy(_promptObject);
        
        // Criar objeto do prompt NO CHÃO
        _promptObject = new GameObject("GroundPrompt");
        _promptObject.transform.SetParent(transform);
        _promptObject.transform.localPosition = new Vector3(0, promptHeight, 0); // Negativo = abaixo
        
        // Adicionar TextMeshPro
        _textMesh = _promptObject.AddComponent<TextMeshPro>();
        _textMesh.text = message;
        _textMesh.fontSize = 2; // Pequeno
        _textMesh.alignment = TextAlignmentOptions.Center;
        _textMesh.color = Color.white;
        _textMesh.fontStyle = FontStyles.Bold;
        
        // Adicionar outline para melhor visibilidade
        _textMesh.outlineWidth = 0.15f;
        _textMesh.outlineColor = Color.black;
        
        // Configurar ordenação
        _textMesh.sortingOrder = 999;
        
        // Começar invisível
        Color color = _textMesh.color;
        _textMesh.color = new Color(color.r, color.g, color.b, 0);
        _promptObject.SetActive(false);
        
        Debug.Log($"Prompt criado na altura: {promptHeight}");
    }

    private void Update()
    {
        if (_playerInRange && Input.GetMouseButtonDown(0))
        {
            HandleInteraction();
        }
    }

    private void HandleInteraction()
    {
        if (DialogueManager.Instance == null || dialogueSo == null)
            return;

        if (DialogueManager.Instance.isDialogueActive)
            DialogueManager.Instance.AdvanceDialogue();
        else
            DialogueManager.Instance.StartDialogue(dialogueSo);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
            ShowPrompt();
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;
            HidePrompt();
        }
    }

    private void ShowPrompt()
    {
        if (_promptObject != null)
        {
            _promptObject.SetActive(true);
            StartCoroutine(FadePrompt(0, 1, 0.2f));
        }
    }

    private void HidePrompt()
    {
        if (_promptObject != null)
        {
            StartCoroutine(FadePrompt(1, 0, 0.2f));
        }
    }

    private IEnumerator FadePrompt(float fromAlpha, float toAlpha, float duration)
    {
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, elapsed / duration);
            
            if (_textMesh != null)
            {
                Color color = _textMesh.color;
                _textMesh.color = new Color(color.r, color.g, color.b, alpha);
            }
            
            yield return null;
        }
        
        if (toAlpha == 0 && _promptObject != null)
        {
            _promptObject.SetActive(false);
        }
    }

    // Método para ajustar altura facilmente
    public void SetPromptHeight(float newHeight)
    {
        promptHeight = newHeight;
        if (_promptObject != null)
        {
            _promptObject.transform.localPosition = new Vector3(0, promptHeight, 0);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Área de interação
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        // Posição do prompt (círculo vermelho)
        Gizmos.color = Color.red;
        Vector3 promptPos = transform.position + new Vector3(0, promptHeight, 0);
        Gizmos.DrawWireSphere(promptPos, 0.1f);
        Gizmos.DrawLine(transform.position, promptPos);
    }
}