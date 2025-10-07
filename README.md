This system is a starting point for the creation of a fake 2D physical light system in Unity. It allows you to create physical light shapes that will conform to the environment.

To get started, check out the Demo scene - hit the play button and then look for the 2 Light GameObjects. Move them around to see how their lights conform to the environment. You can change their settings in real time to make them have a higher resolution, larger cover area, etc through the inspector (Light.cs component).

The lights use a Sprite Shape - which is then drawn to a RenderTexture that is solid black, sans the white area that the Sprite Shape is drawing. These blend into a solid black background (DarknessBackground sprite). As the opacity of the Sprite Shape lowers, the darker the light becomes.

This replaces the URP 2D Light system which has serious limitations (8 lights per object) and is very slow.

Note that this is only a demonstration on how to make 2D physical lights work. You shouldn't plug this into a game scene because it's rebuilding the entire system every frame. Creating the Sprite Shape points is very slow, so you should only do it when the light starts up. The best way to use this in runtime is to save the list of points and put them back into the object when it loads. This is set up for you right now - except we're populating this list every frame. 

Lastly - if a light enters an environment object, you'll get script errors - this is because the points created by the Sprite Shape are going to end up being on top of each other. You can set up a collider for the object to determine when to not generate the Sprite Shape (when it touches an environment object) to correct this.

