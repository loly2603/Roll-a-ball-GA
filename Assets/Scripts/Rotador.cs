using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotador : MonoBehaviour
{
	void Update()
	{
		// Rota el elemento en todas las direcciones
		transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
	}
}