using UnityEngine;

[DefaultExecutionOrder(-1)]
public class Board : MonoBehaviour
{
    private Row[] rows;
    private int rowIndex;
    private int columnIndex;

    private string word; // palavra da rodada

    // As únicas palavras válidas como solução
    private readonly string[] allowedSolutions = new string[] {
        "galinha",
        "farinha"
    };

    private const int WORD_LENGTH = 7;

    private static readonly KeyCode[] SUPPORTED_KEYS = new KeyCode[] {
        KeyCode.A, KeyCode.B, KeyCode.C, KeyCode.D, KeyCode.E, KeyCode.F,
        KeyCode.G, KeyCode.H, KeyCode.I, KeyCode.J, KeyCode.K, KeyCode.L,
        KeyCode.M, KeyCode.N, KeyCode.O, KeyCode.P, KeyCode.Q, KeyCode.R,
        KeyCode.S, KeyCode.T, KeyCode.U, KeyCode.V, KeyCode.W, KeyCode.X,
        KeyCode.Y, KeyCode.Z,
    };

    [Header("Tiles")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    [Header("UI")]
    public GameObject tryAgainButton;
    public GameObject newWordButton;
    public GameObject invalidWordText;

    private void Awake()
    {
        rows = GetComponentsInChildren<Row>();
    }

    private void Start()
    {
        NewGame();
    }

    public void NewGame()
    {
        ClearBoard();

        // Escolha aqui qual solução você quer usar:
        // word = "galinha";
        // word = "farinha";

        // Ou para alternar automaticamente:
        word = allowedSolutions[Random.Range(0, allowedSolutions.Length)];

        word = word.ToLower();

        enabled = true;
    }

    public void TryAgain()
    {
        ClearBoard();
        enabled = true;
    }

    private void Update()
    {
        Row currentRow = rows[rowIndex];

        // BACKSPACE
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            columnIndex = Mathf.Max(columnIndex - 1, 0);
            currentRow.tiles[columnIndex].SetLetter('\0');
            currentRow.tiles[columnIndex].SetState(emptyState);
            invalidWordText.SetActive(false);
            return;
        }

        // ENTER
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (columnIndex == WORD_LENGTH)
                SubmitRow(currentRow);

            return;
        }

        // DIGITAÇÃO NORMAL
        if (columnIndex < WORD_LENGTH)
        {
            for (int i = 0; i < SUPPORTED_KEYS.Length; i++)
            {
                if (Input.GetKeyDown(SUPPORTED_KEYS[i]))
                {
                    char letter = char.ToLower((char)SUPPORTED_KEYS[i]);
                    currentRow.tiles[columnIndex].SetLetter(letter);
                    currentRow.tiles[columnIndex].SetState(occupiedState);

                    columnIndex++;
                    return;
                }
            }
        }
    }

    private void SubmitRow(Row row)
    {
        string guess = row.word.ToLower().Trim();

        if (guess.Length != WORD_LENGTH)
        {
            invalidWordText.SetActive(true);
            return;
        }

        invalidWordText.SetActive(false);

        // Sistema Wordle tradicional
        char[] remaining = word.ToCharArray();

        // PASSO 1 — marcar as letras corretas
        for (int i = 0; i < WORD_LENGTH; i++)
        {
            Tile tile = row.tiles[i];

            if (tile.letter == word[i])
            {
                tile.SetState(correctState);
                remaining[i] = '*'; // marca como usada
            }
        }

        // PASSO 2 — marcar posições erradas
        for (int i = 0; i < WORD_LENGTH; i++)
        {
            Tile tile = row.tiles[i];

            if (tile.state == correctState)
                continue;

            bool found = false;

            for (int j = 0; j < WORD_LENGTH; j++)
            {
                if (remaining[j] == tile.letter)
                {
                    found = true;
                    remaining[j] = '*';
                    break;
                }
            }

            tile.SetState(found ? wrongSpotState : incorrectState);
        }

        // Vitória
        if (guess == word)
        {
            enabled = false;
            return;
        }

        // Próxima linha
        rowIndex++;
        columnIndex = 0;

        if (rowIndex >= rows.Length)
        {
            enabled = false;
        }
    }

    private void ClearBoard()
    {
        foreach (Row row in rows)
        {
            foreach (Tile tile in row.tiles)
            {
                tile.SetLetter('\0');
                tile.SetState(emptyState);
            }
        }

        rowIndex = 0;
        columnIndex = 0;
    }

    private void OnEnable()
    {
        tryAgainButton.SetActive(false);
        newWordButton.SetActive(false);
    }

    private void OnDisable()
    {
        tryAgainButton.SetActive(true);
        newWordButton.SetActive(true);
    }
}
