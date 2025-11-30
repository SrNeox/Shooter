using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace _Source.Scripts
{
    public static class AddressableLoad
    {
        public static Sprite LoadSprite(string spriteReference)
        {
            if (string.IsNullOrEmpty(spriteReference))
                return null;

            var handle = Addressables.LoadAssetAsync<Sprite>(spriteReference);
            handle.WaitForCompletion();
            return handle.Result;
        }
    }
}