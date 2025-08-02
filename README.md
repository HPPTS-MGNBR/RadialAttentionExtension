# RadialAttention Extension for SwarmUI

This extension integrates the [RadialAttention](https://github.com/woct0rdho/ComfyUI-RadialAttn) custom ComfyUI node made by woct0rdho into SwarmUI, providing a user-friendly interface for using Radial Attention.

**This extension doesn't install anything on its own, it only provides a wrapper to use RadialAttention in Generate tab.**

## Installation

1. Follow the installation instructions of [woct0rdho/ComfyUI-RadialAttn](https://github.com/woct0rdho/ComfyUI-RadialAttn)
2. Clone this repo in the `src/Extensions` directory of your SwarmUI installation.
3. Restart SwarmUI.

## Usage

Once installed, the Radial Attention parameters will be available in the advanced settings section of the generation interface. The following parameters are available:

- **Dense Block**: Apply radial attention from which layer (default: 1)
- **Dense Timestep**: Apply radial attention from which timestep (default: 1)
- **Block Size**: Block size for attention (options: 64, 128)
- **Decay Factor**: Controls speed vs. accuracy tradeoff (default: 0.2)

## License

This extension is provided under the MIT License.
