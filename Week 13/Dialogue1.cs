using TMPro;
using UnityEngine;
using System.Collections;
public class Dialogue1 : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] dialogues =
    {
"Over here!",
"Here is a health pack for you.",
"Make sure to pick it up if you lose health!"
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
            //dialogueText.text = "Over here!";
            //second time
            //dialogueText.text = dialogues[1];
            //dialogueText.text = "Here is a health pack for you.";
            //third time
            //dialogueText.text = dialogues[2];
            //dialogueText.text = "Make sure to pick it up if you lose health!";
            yield return new WaitForSeconds(3f);
        }
        dialogueText.text = "";
    }
}