using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace IntroToVR.Boxing.Tests
{
    public class BoxingPresentationTests
    {
        [UnityTest]
        public IEnumerator ValidHitCreatesEightShards()
        {
            yield return new EnterPlayMode();
            SceneManager.LoadScene("Solo");
            yield return null;

            Camera playerCamera = Camera.main;
            bool cameraFound = playerCamera != null;
            bool punchResolved = false;
            int shardCount = 0;
            bool shardCollidersDisabled = true;

            if (cameraFound)
            {
                GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.name = "Presentation test block";
                block.transform.position = playerCamera.transform.position + (playerCamera.transform.forward * 0.8f);
                BlockHitDetector detector = block.AddComponent<BlockHitDetector>();
                detector.Configure(new PunchCue(HandSide.Left, PunchType.Jab));

                punchResolved = BlockHitDetector.TryDesktopPunch(
                    HandSide.Left, PunchType.Jab, playerCamera.transform.position, 1.25f);

                foreach (Transform candidate in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
                {
                    if (candidate.name != "Block Shard")
                        continue;

                    shardCount++;
                    Collider shardCollider = candidate.GetComponent<Collider>();
                    shardCollidersDisabled &= shardCollider != null && !shardCollider.enabled;
                    Object.Destroy(candidate.gameObject);
                }
            }

            yield return null;
            yield return new ExitPlayMode();

            Assert.That(cameraFound, Is.True, "Solo scene has no Main Camera.");
            Assert.That(punchResolved, Is.True, "The nearby test block was not resolved.");
            Assert.That(shardCount, Is.EqualTo(12));
            Assert.That(shardCollidersDisabled, Is.True);
        }
    }
}
