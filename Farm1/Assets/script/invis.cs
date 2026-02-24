using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class invis : MonoBehaviour
{
    public ParticleSystem _particleSystem;
    public Animator animat;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "ss")
        {
            
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.enabled = false;

        }
    }
  public  void PlayPartSis()
    {
        _particleSystem.Play();
      

    }
    
}
