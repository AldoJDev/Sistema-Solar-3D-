using UnityEngine;
using System.Collections;

public class ChangeLookAtTarget : MonoBehaviour {

	public GameObject target; // the target that the camera should look at

	void Start() {
		if (target == null)
		{
			target = this.gameObject;
			Debug.Log ("ChangeLookAtTarget target not specified. Defaulting to parent GameObject");
		}
	}

	// Called when MouseDown on this gameObject
	void OnMouseDown () {
		// change the target of the LookAtTarget script to be this gameobject.
		LookAtTarget.target = target;
		Camera.main.fieldOfView = 60*target.transform.localScale.x;

		// -----------------------------------------------------------------------------------
		// Adicione o código para gerenciar a música aqui
		// -----------------------------------------------------------------------------------

		// 1. Parar a música de todos os outros planetas
		foreach (PlanetAudioController controller in PlanetAudioController.allPlanetAudioControllers)
		{
            if (controller != null && controller.gameObject != this.gameObject) // Garante que não pare a música do planeta clicado
            {
                controller.StopPlanetMusic();
            }
		}

		// 2. Tocar a música do planeta clicado
		PlanetAudioController currentPlanetAudio = GetComponent<PlanetAudioController>();
		if (currentPlanetAudio != null)
		{
			currentPlanetAudio.PlayPlanetMusic();
		}
	}
}