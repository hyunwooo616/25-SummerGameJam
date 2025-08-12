using System;
using UnityEngine;

public class Landing : MonoBehaviour
{
 [SerializeField] ParticleSystem ps;
 [SerializeField] ParticleSystem ps1;


 public void ParticlePlay()
 {
  ps.Play();
  ps1.Play();
 }

}
