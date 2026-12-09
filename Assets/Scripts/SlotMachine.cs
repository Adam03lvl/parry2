using UnityEngine;
using UnityEngine.InputSystem;

enum State{
  Lose,
  Open
}

public class SlotMachine : MonoBehaviour
{
  int score = 10;

  public int slot1;
  public int slot2;
  public int slot3;

  InputAction pull;
  InputAction parry;

  bool result = false;

  void Start()
  {
    pull = InputSystem.actions.FindAction("Pull");
    parry = InputSystem.actions.FindAction("Parry");
  }

  void Update()
  {
    if(pull.WasPressedThisFrame()){
      if(score<1)
        return;

      score--;
      result = Run();
    }

    if(result) {
      Debug.Log("YOU WON");

      score*=2;
      result = false;
    }

    Debug.Log($"SCORE: {score}");
  }

  bool Run(){
    slot1 = Random.Range(0, 5);
    slot2 = Random.Range(0, 5);
    slot3 = Random.Range(0, 5);

    return slot1 == slot2 && slot2 == slot3;
  }
}
