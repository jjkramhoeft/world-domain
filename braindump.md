# Work in progrss - Notes & Thoughts

This document contains unstructured parts of prompts for futurer work

## Portraits

On the local network is a machine with ComfyUI setup, and when it is up and running it can be used to generate images and text.
For each person the main image is a portrait.
The rest of the images can be full person images and will vary with gear and dress. 
These will also take the portrait for input for consistent looks.

ComfyUI is a GUI for Stable Diffusion, and it can be used to generate images from text prompts. It can also be used to generate images from other images, which is useful for generating consistent looks for characters.
But it updates frequently same is models, nodes and workflows, so keep most of the prompt generation here in this repo, and only use the ComfyUI machine for generating images.

It listens to port 8188 on 0.0.0.0

Other older solutions also use ComfyUI - one can be found here:
C:\Workspace\jjk\IdleGame\Generator\PictureGenerator.cs

Keep the textual prompt with the description of the picture separate from the ComfyUI workflow - to make it easyer to change model and workflow.

All Images are 1024 x 1024 for now.

Make a set/list of models/workflows that can be used for generating portraits, and keep them in a separate file. 
This will make it easy to switch between different models and workflows as needed.

Include some functionality to test if ComfyUI is up and running.
and some functionality to test if the model is loaded and ready to generate images.

I currently plan on useing the following workflows

* For portraits: image_flux3_klein_destilled_t2i

  "C:\Workspace\world-domain\docs\image_flux3_klein_distilled_t2i.json"

  I have it from the ComfyUI template named: FLUX 3 Image Klein Distilled: Text to Image

* For full body:  image-flux3_klein_destilled_image_edit

  "C:\Workspace\world-domain\docs\image_flux3_klein_distilled_image_edit.json"

  I have it from the ComfyUI template named: FLUX 3 Image Klein Distilled: Image Edit

## War and Strife

Not yet defined. Only inter Kingdom faction struggles are yet covered.

## Biomes

### Generation parameters

More warp on temp and humidity - to get 'thinner' belts of the same biomes.

Perhaps less low temp.

## Note on vocation

* 60% food (most in villages)
* 20% production
* 10% service

### Base Ability Additions

* Humor

For NPCs

* Allignment / Good-Evil
* Allignment / Lawfull-Chaotic
* Sanity
* Honor
  
### Current Values

* Health / Hit Points
* Stress
* Hunger
* Thirst
* Wealth / Coins
* Gear / Dress / Looks / Cleanliness
* Heroism/Reputation

----

The gamestate (or whatever it is called) contains the following:

- changes to the game world.
- Player Info, current location: coordinates, kingdom, county, hamlet.
- images style type, and image background type.
- ComfyUI workflow and model used for generating the images.

The Foundation holds

- seed

I would like to expand the foundation to hold more information about how the world is generated.

A new static (smart enum) class that holds the image generation style. Start with the following styles:
  * Realistic Photography
  * Cartoon
  * Anime
  * Painted (take current one from PicturePrompt's Style) - this should be the default style.
  
Refactor the PicturePrompt to use this new class instead of the current string based style.

A new static (smart enum) class that holds the image generation background. Start with the following backgrounds:
  * a green field with a blue sky and some clouds
  * white
  * black
  * neutral (take current one from last part of PicturePrompt's PortraitFrame) - this should be the default background.
   
Refactor the PicturePrompt to use this new class instead of the current sbackground.

