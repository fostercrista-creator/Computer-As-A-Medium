using TMPro;
using UnityEngine;
using System.Collections;
public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] dialogues =
    {
"Hey, you!",
"Can you help us with those monsters",
"Be careful! They made some traps too!"
};
    // Start is called once before the first execution of Update after theMonoBehaviour is created
void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ShowDialogue());
        }
    }
    IEnumerator ShowDialogue()
    {
        for (int i = 0; i < dialogues.Length; i++)
        {
            dialogueText.text = dialogues[i];
            //dialogueText.text = dialogues[0];
            //dialogueText.text = "Hello, Player!";
            //second time
            //dialogueText.text = dialogues[1];
            //dialogueText.text = "Can you help us with those monsters";
            //third time
            //dialogueText.text = dialogues[2];
            //dialogueText.text = "Be careful! They made some traps too!";
            yield return new WaitForSeconds(3f);
        }
        dialogueText.text = "";
    }
}