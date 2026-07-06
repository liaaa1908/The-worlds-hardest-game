using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movimentoinimigosdireita : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float velocidade = 3f;
    public float distanciaMovimento = 6f;
    public bool moverNaHorizontal = true;

    private Vector2 posicaoInicial;

    void Start()
    {
        // Salva a posição onde o inimigo começou na fase
        posicaoInicial = transform.position;
    }

    void Update()
    {
        // Calcula o deslocamento de ida e volta usando PingPong
        float deslocamento = Mathf.PingPong(Time.time * velocidade, distanciaMovimento);

        if (moverNaHorizontal)
        {
            // SUBTRAI o deslocamento para começar indo para a ESQUERDA
            transform.position = new Vector2(posicaoInicial.x - deslocamento, posicaoInicial.y);
        }
        else
        {
            // SUBTRAI o deslocamento para começar indo para BAIXO
            transform.position = new Vector2(posicaoInicial.x, posicaoInicial.y - deslocamento);
        }
    }
}