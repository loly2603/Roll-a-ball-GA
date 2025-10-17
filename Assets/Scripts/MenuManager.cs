using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
	// Índices según tu Build Settings
	private const int INDICE_MENU = 0;
	private const int INDICE_NIVEL1 = 1;  // "Juego" - Nivel 1
	private const int INDICE_NIVEL2 = 2;
	private const int INDICE_NIVEL3 = 3;
	private const int INDICE_NIVEL4 = 4;
	private const int INDICE_NIVEL5 = 5;
	private const int INDICE_OPCIONES = 6;

	// Botón PRINCIPAL "Jugar" - Va al Nivel 1
	public void Jugar()
	{
		SceneManager.LoadScene(INDICE_NIVEL1); // Nivel 1
	}

	// Botón "Opciones"
	public void AbrirOpciones()
	{
		SceneManager.LoadScene(INDICE_OPCIONES);
	}

	// Botón "Volver al Menú"
	public void VolverAlMenu()
	{
		SceneManager.LoadScene(INDICE_MENU);
	}

	// NUEVA FUNCIÓN: Salir del juego
	public void Salir()
	{
		// Cierra la aplicación
		Application.Quit();

		// Para ver que funciona en el Editor, mostramos un mensaje
		#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
		#endif
	}
}