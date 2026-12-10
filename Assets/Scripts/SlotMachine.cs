using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; 
using System.Collections;
using System.Collections.Generic;

enum State{
  Intro,
  Ready,
  Running,
  Parry
}

public class SlotMachine : MonoBehaviour
{
  public int slot1;
  public int slot2;
  public int slot3;

  public GameObject normalView;
  public GameObject parryView;

  public GameObject handIdle;
  public GameObject handPunch;

  [SerializeField] AudioSource parrySound;
  [SerializeField] AudioSource jackpotSound;
  [SerializeField] AudioSource slotsSound;
  [SerializeField] AudioSource failedParrySound;

  [SerializeField] TextMeshProUGUI scoreText;

  int sid = 0;
  public GameObject Overlay;
  [SerializeField] GameObject hint;
  [SerializeField] List<GameObject> story = new List<GameObject>();

  [SerializeField] Animator slotAnim1;
  [SerializeField] Animator slotAnim2;
  [SerializeField] Animator slotAnim3;

  State state = State.Intro;

  InputAction pull;
  InputAction parry;

  bool result = false;
  bool isPunching = false;
  bool shouldRun = false;
  float timer=0f;

  [SerializeField] float runTime=4f; 
  [SerializeField] float parryTime=0.4f; 
  [SerializeField] float handAnimTime = 0.5f;
  [SerializeField] int score = 10;


  void Start()
  {
    pull = InputSystem.actions.FindAction("Pull");
    parry = InputSystem.actions.FindAction("Parry");
    story[sid].SetActive(true);
  }

  void Update()
  {
    if(state == State.Intro)
      handleIntro();

    scoreText.text = score.ToString();
    setVisualState();

    slotAnim1.SetBool("Running", state == State.Running);
    slotAnim2.SetBool("Running", state == State.Running);
    slotAnim3.SetBool("Running", state == State.Running);

    if(state == State.Parry){
      timer += Time.deltaTime;

      if(timer > parryTime){
        if(result) {
          jackpotSound.Play();
          score*=2;
        }
        state = State.Ready;
        return;
      }

      if(parry.WasPressedThisFrame()){

        if(result) failedParrySound.Play();
        else parrySound.Play();

        toggleHand();
        shouldRun = true;
        state = State.Ready;
      }else return;
    }

    timer = 0;

    if(state == State.Ready && (pull.WasPressedThisFrame() || shouldRun)){
      if(score<1 && !shouldRun)
        return;

      state = State.Running;

      if(shouldRun)
        StartCoroutine(DelayHand(handAnimTime));
      else
        score--;

      slotsSound.Play();
      shouldRun = false;
      StartCoroutine(DelayRun(runTime));
    }
  }

  void setVisualState(){
    bool parry = state == State.Parry;
    parryView.SetActive(parry);
    normalView.SetActive(!parry);
  }

  void toggleHand(){
    isPunching = !isPunching;
    handPunch.SetActive(isPunching);
    handIdle.SetActive(!isPunching);
  }

  int pickIcon(){
    System.Random rng = new System.Random();
    int iCount1 = 30;
    int iCount2 = 10;
    int iCount3 = 6;
    int iCount4 = 3;
    int iCount5 = 1;
    int iconCnt = iCount1 + iCount2 + iCount3 + iCount4 + iCount5;

    double prob1 = (double) iCount1/iconCnt;
    double prob2 = (double) iCount2/iconCnt;
    double prob3 = (double) iCount3/iconCnt;
    double prob4 = (double) iCount4/iconCnt;
    double prob5 = (double) iCount5/iconCnt;

    double prob = rng.NextDouble();

    if (prob < prob1)
        return 4;
    if (prob < prob1 + prob2)
        return 2;
    if (prob < prob1 + prob2 + prob3)
        return 1;
    if (prob < prob1 + prob2 + prob3 + prob4)
        return 3;
    return 0;
  }

  void Run(){
    slot1 = pickIcon();
    slot2 = pickIcon();
    slot3 = pickIcon();

    slotAnim1.SetInteger("Emblem", slot1);
    slotAnim2.SetInteger("Emblem", slot2);
    slotAnim3.SetInteger("Emblem", slot3);

    result = (slot1 == slot2 && slot2 == slot3);

    state = State.Parry;
  }

  IEnumerator DelayRun(float s) 
  {
    yield return new WaitForSeconds(s);
    Run();
    slotsSound.Stop();
  }

  IEnumerator DelayHand(float s) 
  {
    yield return new WaitForSeconds(s);
    toggleHand();
  }
  
  void handleIntro(){
    if(parry.WasPressedThisFrame()){
      sid++;
      story[sid-1].SetActive(false);
      if(sid == 4){
        Overlay.SetActive(false);
        hint.SetActive(false);
        state = State.Ready;
        scoreText.gameObject.SetActive(true);
        return;
      }
      story[sid].SetActive(true);
    }
  }
}
