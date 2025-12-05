using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")] 
    public Image portrait;
    public CanvasGroup canvasGroup;
    public TMP_Text actorName;
    public TMP_Text dialogueText;

    public DialogueSO currentDialogue;
    private int dialogueIndex;
    public bool isDialogueActive;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void StartDialogue(DialogueSO dialogueSO)
    {
        if (dialogueSO == null || dialogueSO.lines == null || dialogueSO.lines.Length == 0)
        {
            Debug.LogError("StartDialogue: DialogueSO inválido!");
            return;
        }

        currentDialogue = dialogueSO;
        dialogueIndex = 0;
        isDialogueActive = true;
        ShowDialogue();
    }

    public void AdvanceDialogue()
    {
        if (currentDialogue == null)
        {
            Debug.LogError("AdvanceDialogue: currentDialogue é null!");
            EndDialogue();
            return;
        }

        // CORREÇÃO: Verifica se ainda há linhas PARA MOSTRAR
        // dialogueIndex aponta para a PRÓXIMA linha a ser mostrada
        if (dialogueIndex < currentDialogue.lines.Length)
        {
            ShowDialogue();
        }
        else
        {
            // Já mostrou todas as linhas
            EndDialogue();
        }
    }

    private void ShowDialogue()
    {
        if (currentDialogue == null || currentDialogue.lines == null)
        {
            Debug.LogError("ShowDialogue: currentDialogue ou lines é null!");
            EndDialogue();
            return;
        }

        // Verificar se o índice está dentro dos limites
        if (dialogueIndex >= currentDialogue.lines.Length)
        {
            Debug.LogError($"ShowDialogue: Índice {dialogueIndex} fora dos limites (total: {currentDialogue.lines.Length})");
            EndDialogue();
            return;
        }

        DialogueLine line = currentDialogue.lines[dialogueIndex];
        
        if (line == null || line.speaker == null)
        {
            Debug.LogError($"ShowDialogue: linha {dialogueIndex} ou speaker é null!");
            dialogueIndex++; // Pula linha com erro
            AdvanceDialogue(); // Tenta próxima
            return;
        }

        // Atualizar UI
        if (portrait != null && line.speaker.portrait != null)
            portrait.sprite = line.speaker.portrait;
            
        if (actorName != null)
            actorName.text = line.speaker.actorName;
            
        if (dialogueText != null)
            dialogueText.text = line.text;
       
        // Mostrar UI
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        
        // IMPORTANTE: Incrementar DEPOIS de mostrar
        dialogueIndex++;
        
        Debug.Log($"Mostrada linha {dialogueIndex-1} de {currentDialogue.lines.Length}");
    }

    public void EndDialogue()
    {
        Debug.Log("Diálogo encerrado");
        
        isDialogueActive = false;
        dialogueIndex = 0;
        currentDialogue = null;
        
        // Esconder UI
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}