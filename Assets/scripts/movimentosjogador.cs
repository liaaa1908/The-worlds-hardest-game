using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovimentoJogador : MonoBehaviour
{
    public float velocidade = 5f;

    void Update()
    {
        float movimentoX = Input.GetAxisRaw("Horizontal");
        float movimentoY = Input.GetAxisRaw("Vertical");

        Vector2 direcao = new Vector2(movimentoX, movimentoY).normalized;
        transform.Translate(direcao * velocidade * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Inimigo"))
        {
            ReiniciarFase();
        }
    }

    void ReiniciarFase()
    {
        string Fase1 = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(Fase1);
    }
}
   
    