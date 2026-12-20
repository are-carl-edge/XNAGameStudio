StoreEffectTechniqueInMeshName(
            NodeContent input, ContentProcessorContext context)
        {
            MeshContent mesh = input as MeshContent;
            if (mesh != null)
            {
                foreach (GeometryContent geom in mesh.Geometry)
                {
                    EffectMaterialContent effectMaterial =
                        geom.Material as EffectMaterialContent;
                    if (effectMaterial != null)
                    {
                        if (effectMaterial.OpaqueData.ContainsKey("technique"))
                        {
                            // Store technique here! (OpaqueData["technique"] is an
                            // int32) If we have multiple mesh parts in our mesh object,
                            // there will be multiple techniques listed at the end of
                            // our mesh name.
                            input.Name =
                                input.Name + effectMaterial.OpaqueData["technique"];
                        }
                    }
                }
            }
Static string = "https://www.twitch.tv/bugfishhhh/clip/HonorableGoodSpiderChefFrank-ZAWE6Ks4kSy-KLt0 https://docs.google.com/document/d/1dE8jfuvKsTnOD7yYw1XYCdQCVKnWfvmLQF5WodnAZZE/edit?usp=sharing And a light that waits for you.🌿 Gameplay scene: Mountain Ranger🕯️ KeepTheLightOn: Maintain the mountain lantern.🪢 Rope Memory: Remember the path through the valley.🐟 Koi Pond: Reflect the moonbeam across the water."
