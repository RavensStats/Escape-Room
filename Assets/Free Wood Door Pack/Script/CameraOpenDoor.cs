using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CameraDoorScript
{
public class CameraOpenDoor : MonoBehaviour {
	public float DistanceOpen=3;
	public GameObject text;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		RaycastHit hit;
		if (Physics.Raycast (transform.position, transform.forward, out hit, DistanceOpen)) {
				if (hit.transform.GetComponent<DoorScript.Door> ()) {
					text.SetActive(true);
					// Set text value for UI Text or TMP
					var uiText = text.GetComponent<UnityEngine.UI.Text>();
					if (uiText != null)
						uiText.text = "Press E to use.";
					var tmpText = text.GetComponent<TMPro.TextMeshProUGUI>();
					if (tmpText != null)
						tmpText.text = "Press E to use.";

					if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
						hit.transform.GetComponent<DoorScript.Door>().OpenDoor();
				} else {
					text.SetActive(false);
				}
		}else{
			text.SetActive (false);
		}
	}
}
}
