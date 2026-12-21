using UnityEngine;

public class GearLogic : MonoBehaviour
{
    public GameObject leftGear;
    public GameObject rightGear;
    public AnimationClip leftGearFoldIn;
    public AnimationClip leftGearFoldOut;
    public AnimationClip rightGearFoldIn;
    public AnimationClip rightGearFoldOut;
    public float landingLevel = 35f;

    private float lastFrameY;
    private Animation leftAnimation;
    private Animation rightAnimation;

    void Start()
    {
        leftAnimation = SetupAnimation(leftGear, leftGearFoldIn, leftGearFoldOut);
        rightAnimation = SetupAnimation(rightGear, rightGearFoldIn, rightGearFoldOut);

        // Use the same transform that Update() reads.
        lastFrameY = transform.position.y;

        PlayFoldOut(); // gear down at start
    }

    private Animation SetupAnimation(GameObject gear, AnimationClip foldIn, AnimationClip foldOut)
    {
        if (gear == null)
            return null;

        Animation animation = gear.GetComponent<Animation>();
        if (animation == null)
            animation = gear.AddComponent<Animation>();

        animation.playAutomatically = false;
        animation.wrapMode = WrapMode.Once;
        animation.cullingType = AnimationCullingType.AlwaysAnimate;

        if (animation.GetClip(foldIn.name) == null)
            animation.AddClip(foldIn, foldIn.name);

        if (animation.GetClip(foldOut.name) == null)
            animation.AddClip(foldOut, foldOut.name);

        // The empty Animator controllers don't do anything; disable them.
        Animator animator = gear.GetComponent<Animator>();
        if (animator != null)
            animator.enabled = false;

        return animation;
    }

    void Update()
    {
        float currentY = transform.position.y;

        if (lastFrameY <= landingLevel && currentY > landingLevel)
        {
            PlayFoldIn();
        }
        else if (lastFrameY >= landingLevel && currentY < landingLevel)
        {
            PlayFoldOut();
        }

        lastFrameY = currentY;

        if (Input.GetKeyDown(KeyCode.G))
            PlayFoldIn();

        if (Input.GetKeyDown(KeyCode.H))
            PlayFoldOut();
    }

    private void PlayFoldIn()
    {
        if (leftAnimation != null) leftAnimation.Play(leftGearFoldIn.name);
        if (rightAnimation != null) rightAnimation.Play(rightGearFoldIn.name);
        Debug.Log("Gear: fold IN");
    }

    private void PlayFoldOut()
    {
        if (leftAnimation != null) leftAnimation.Play(leftGearFoldOut.name);
        if (rightAnimation != null) rightAnimation.Play(rightGearFoldOut.name);
        Debug.Log("Gear: fold OUT");
    }
}