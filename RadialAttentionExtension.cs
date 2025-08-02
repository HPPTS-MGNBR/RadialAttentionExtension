using Newtonsoft.Json.Linq;
using SwarmUI.Builtin_ComfyUIBackend;
using SwarmUI.Core;
using SwarmUI.Text2Image;

// NOTE: Namespace must NOT contain "SwarmUI" (this is reserved for built-ins)
namespace SwarmRadialAttentionExtension;

// NOTE: Classname must match filename
public class RadialAttentionExtension : Extension
{
    // Parameters
    public static T2IRegisteredParam<int> DenseBlock, DenseTimestep, BlockSize;
    public static T2IRegisteredParam<double> DecayFactor;
    
    // Parameter group
    public static T2IParamGroup RadialAttentionGroup;

    // OnInit is called when the extension is loaded
    public override void OnInit()
    {
        // Map the ComfyUI node to the feature
        ComfyUIBackendExtension.NodeToFeatureMap["PatchRadialAttn"] = "radial_attention";
        
        // Create parameter group
        RadialAttentionGroup = new("Radial Attention", Toggles: true, Open: false, IsAdvanced: true, 
            Description: "Applies Radial Attention to improve generation efficiency while maintaining quality.");
        
        // Register parameters
        DenseBlock = T2IParamTypes.Register<int>(new(
            Name: "Dense Block",
            Description: "Apply radial attention from which layer.\nDefault: 1",
            Default: "1",
            Min: 0,
            Max: 40,
            Step: 1,
            Group: RadialAttentionGroup,
            OrderPriority: 1,
            ViewType: ParamViewType.SLIDER,
            FeatureFlag: "radial_attention"
        ));
        
        DenseTimestep = T2IParamTypes.Register<int>(new(
            Name: "Dense Timestep",
            Description: "Apply radial attention from which timestep.\nDefault: 2",
            Default: "1",
            Min: 0,
            Max: 100,
            Step: 1,
            Group: RadialAttentionGroup,
            OrderPriority: 2,
            ViewType: ParamViewType.SLIDER,
            FeatureFlag: "radial_attention"
        ));
        
        BlockSize = T2IParamTypes.Register<int>(new(
            Name: "Block Size",
            Description: "Block size for attention. Larger values are more accurate but slower.\nDefault: 128",
            Default: "128",
            Min: 64,
            Max: 128,
            Step:64,
            Group: RadialAttentionGroup,
            OrderPriority: 3,
            ViewType: ParamViewType.SLIDER,
            FeatureFlag: "radial_attention"
        ));
        
        DecayFactor = T2IParamTypes.Register<double>(new(
            Name: "Decay Factor",
            Description: "Controls speed vs. accuracy tradeoff. Lower is faster, higher is more accurate.\nDefault: 0.2",
            Default: "0.2",
            Min: 0.0,
            Max: 1.0,
            Step: 0.1,
            Group: RadialAttentionGroup,
            OrderPriority: 4,
            ViewType: ParamViewType.SLIDER,
            FeatureFlag: "radial_attention"
        ));
        
        // Add workflow generation step
        WorkflowGenerator.AddModelGenStep(g =>
        {
            // Check if RadialAttention is enabled (any parameter is set)
            if (g.UserInput.TryGet(DenseBlock, out int denseBlock) ||
                g.UserInput.TryGet(DenseTimestep, out int denseTimestep) ||
                g.UserInput.TryGet(BlockSize, out int blockSize) ||
                g.UserInput.TryGet(DecayFactor, out double decayFactor))
            {
                // Create the PatchRadialAttn node
                string radialAttnNodeId = g.CreateNode("PatchRadialAttn", new JObject()
                {
                    ["model"] = g.LoadingModel,
                    ["dense_block"] = g.UserInput.Get(DenseBlock, 1),
                    ["dense_timestep"] = g.UserInput.Get(DenseTimestep, 1),
                    ["block_size"] = g.UserInput.Get(BlockSize, 128),
                    ["decay_factor"] = g.UserInput.Get(DecayFactor, 0.2)
                });
                
                // Update the loading model
                g.LoadingModel = [radialAttnNodeId, 0];
            }
        }, priority: -6.5);
    }
}