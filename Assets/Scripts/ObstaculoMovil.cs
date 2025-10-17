using UnityEngine;

public class ObstaculoMovil : MonoBehaviour
{
	public float velocidad = 4f;
	private bool moviendoDerecha = true;
	private float limiteDerecho = 8f;   // Extremo derecho del laberinto
	private float limiteIzquierdo = -8f; // Extremo izquierdo del laberinto

	void Start()
	{
		// Empezar en el extremo izquierdo
		transform.position = new Vector3(limiteIzquierdo, 1f, 0f);
	}

	void Update()
	{
		if (moviendoDerecha)
		{
			// Moverse hacia la derecha
			transform.Translate(Vector3.right * velocidad * Time.deltaTime);

			// Si llega al extremo derecho, cambiar dirección
			if (transform.position.x >= limiteDerecho)
			{
				moviendoDerecha = false;
			}
		}
		else
		{
			// Moverse hacia la izquierda
			transform.Translate(Vector3.left * velocidad * Time.deltaTime);

			// Si llega al extremo izquierdo, cambiar dirección
			if (transform.position.x <= limiteIzquierdo)
			{
				moviendoDerecha = true;
			}
		}
	}
}