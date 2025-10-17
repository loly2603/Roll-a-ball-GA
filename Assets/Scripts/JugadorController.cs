using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class JugadorController : MonoBehaviour {
	private Rigidbody rb;
	private int contador;
	private int puntosCubos;
	private int puntosAnillos;
	public Text textoContador, textoGanar;
	public float velocidad;

	// Audio
	public AudioSource audioMusica;
	public AudioClip sonidoCubo;

	// Timer y juego
	private float tiempoRestante;
	public Text textoTimer;
	private bool juegoActivo = true;

	void Start () {
		rb = GetComponent<Rigidbody>();
		contador = 0;
		puntosCubos = 0;
		puntosAnillos = 0;

		// CONFIGURAR TIEMPO SEGÚN NIVEL ACTUAL
		ConfigurarTiempoPorNivel();

		setTextoContador();
		textoGanar.text = "";
		ActualizarTimer();

		if (audioMusica != null)
			audioMusica.Play();
	}

	void ConfigurarTiempoPorNivel()
	{
		string nombreEscena = SceneManager.GetActiveScene().name;
		int indiceEscena = SceneManager.GetActiveScene().buildIndex;

		if (nombreEscena == "Juego" || indiceEscena == 1) // Nivel 1
			tiempoRestante = 60f;
		else if (nombreEscena == "Nivel2" || indiceEscena == 3) // Nivel 2
			tiempoRestante = 50f;
		else if (nombreEscena == "Nivel3" || indiceEscena == 4) // Nivel 3
			tiempoRestante = 45f;
		else if (nombreEscena == "Nivel4" || indiceEscena == 5) // Nivel 4
			tiempoRestante = 45f;
		else if (nombreEscena == "Nivel5" || indiceEscena == 6) // Nivel 5
			tiempoRestante = 40f;
		else
			tiempoRestante = 60f; // Por defecto
	}

	void Update () {
		if (juegoActivo) {
			tiempoRestante -= Time.deltaTime;
			ActualizarTimer();

			if (tiempoRestante <= 0) {
				tiempoRestante = 0;
				juegoActivo = false;
				PerderJuego();
			}
		}
	}

	void FixedUpdate () {
		if (!juegoActivo) return;
		float movimientoH = Input.GetAxis("Horizontal");
		float movimientoV = Input.GetAxis("Vertical");
		Vector3 movimiento = new Vector3(movimientoH, 0.0f, movimientoV);
		rb.AddForce(movimiento * velocidad);
	}

	void OnTriggerEnter(Collider other) {
		if (!juegoActivo) return;

		if (other.gameObject.CompareTag ("Coleccionable")) {
			other.gameObject.SetActive (false);
			contador = contador + 1;
			puntosCubos = puntosCubos + 1;
			AudioSource.PlayClipAtPoint(sonidoCubo, transform.position);
			setTextoContador();
		}
		else if (other.gameObject.CompareTag ("Anillo")) {
			other.gameObject.SetActive (false);
			contador = contador + 2;
			puntosAnillos = puntosAnillos + 1;
			if (audioMusica != null && audioMusica.isPlaying)
				audioMusica.Stop();
			setTextoContador();
		}
	}

	void setTextoContador(){
		int cubosObjetivo = 6;
		int anillosObjetivo = 6;
		int totalObjetivo = 18;

		// CONFIGURAR OBJETIVOS SEGÚN NIVEL
		ConfigurarObjetivosPorNivel(ref cubosObjetivo, ref anillosObjetivo, ref totalObjetivo);

		// CORREGIDO: Sin interpolated strings
		textoContador.text = "Cubos: " + puntosCubos + "/" + cubosObjetivo + " | Anillos: " + puntosAnillos + "/" + anillosObjetivo + " | Total: " + contador + "/" + totalObjetivo;

		if (contador >= totalObjetivo) {
			textoGanar.text = "¡NIVEL COMPLETADO!";
			textoGanar.color = Color.green;
			juegoActivo = false;

			// PASAR AL SIGUIENTE NIVEL AUTOMÁTICAMENTE
			Invoke("SiguienteNivel", 2f);
		}
	}

	void ConfigurarObjetivosPorNivel(ref int cubosObjetivo, ref int anillosObjetivo, ref int totalObjetivo)
	{
		string nombreEscena = SceneManager.GetActiveScene().name;
		int indiceEscena = SceneManager.GetActiveScene().buildIndex;

		if (nombreEscena == "Juego" || indiceEscena == 1) // Nivel 1
		{
			cubosObjetivo = 6;
			anillosObjetivo = 6;
			totalObjetivo = 18;
		}
		else if (nombreEscena == "Nivel2" || indiceEscena == 3) // Nivel 2
		{
			cubosObjetivo = 8;
			anillosObjetivo = 6;
			totalObjetivo = 20;
		}
		else if (nombreEscena == "Nivel3" || indiceEscena == 4) // Nivel 3
		{
			cubosObjetivo = 10;
			anillosObjetivo = 6;
			totalObjetivo = 22;
		}
		else if (nombreEscena == "Nivel4" || indiceEscena == 5) // Nivel 4
		{
			cubosObjetivo = 10;
			anillosObjetivo = 6;
			totalObjetivo = 22;
		}
		else if (nombreEscena == "Nivel5" || indiceEscena == 6) // Nivel 5
		{
			cubosObjetivo = 10;
			anillosObjetivo = 6;
			totalObjetivo = 22;
		}
	}

	void ActualizarTimer() {
		if (textoTimer != null)
			textoTimer.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString() + "s";
	}

	void PerderJuego() {
		textoGanar.text = "¡TIEMPO AGOTADO!";
		textoGanar.color = Color.red;
		textoGanar.fontSize = 24;
		Invoke("VolverAlMenu", 3f);
	}

	// NUEVO: Pasar al siguiente nivel automáticamente
	void SiguienteNivel() {
		int indiceActual = SceneManager.GetActiveScene().buildIndex;
		int siguienteNivel = indiceActual + 1;

		// Verificar si existe el siguiente nivel
		if (siguienteNivel < SceneManager.sceneCountInBuildSettings)
		{
			SceneManager.LoadScene(siguienteNivel);
		}
		else
		{
			// Si no hay más niveles, volver al menú
			VolverAlMenu();
		}
	}

	void VolverAlMenu() {
		SceneManager.LoadScene(0);
	}
}