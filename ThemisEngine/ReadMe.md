# Themis Engine

Themis is the Greek goddess of justice, divine order, and law. A game engine defines the underlying order of the game.

It's built on MonoGame, which has roots in XNA.

## Features

### Spaces and Controls

Much like how a file folder can contain files and other folders, creating a nested tree like structure, spaces can contain controls and other spaces. Controls are things like buttons or sprites or text fields or timers, ect.

A new space is defined by inheriting from the BaseSpace class. It should then be added to a space, unless it's the top level space, in which case it will be passed into the engine's constructor.
A new control is defined by implementing either or both of the IPaintable and IUpdatable interfaces. It should then be added to a space.

A child space has a reference to it's parent space which is automatically set when the child space is added to the parent's collection of children. This lets the child modify the parent, for example by deleting itself from the child collection, or creating another space and adding it to the parent's child collection.

### IPaintable and IUpdatable

Controls can implement one or both of these interfaces. Something like a timer that triggers an action wouldn't need to be drawn. Something like a logo sprite might just need to be drawn, but has no logic to execute on update. The space that contains the control will call update or draw on the control depending on if it implements the required interface.

(In order to not conflict with the existing IDrawable interface in monogame, IPaintable was used instead.)

### Moving spaces (Not supported yet)

Spaces have an offset that's passed to their controls and child spaces when they're drawn. Moving a space means moving/changing this offset. This lets the controls inside of a space move with the space. Controls should draw themselves relative to this point, not relative to the screen. Unless that's what you want. I'm not your mom.

For example, if you want the space to move up when the scroll wheel is used, you could create a control that checks mouse state on update, and adjusts the space's offset. The space would then pass this offset to everything that's drawn inside of it.

### Mouse Input

The MouseInput class wraps the XNA MouseState class and adds some logic to detect mouse clicks and format the mouse location. It also tracks if a control has handled a click yet, so that other controls ignore it. An instance of the class is passed as an argument in the Update method.

### Keyboard Input (Not supported yet)

The state of the keyboard will eventually be passed around during update, similar to the mouse state.

### Colors

The static ColorScheme class tracks colors and provides a dictionary where you can add your own colors. Ideally you would load your colors into ColorScheme on start up and then have all the controls use them. Then changing colors during runtime should change them everywhere. The controls that come with the engine default to these colors.

## TODO:
Add offset to draw method (TODO: What does this mean?)
Add keyboard input
Implement adding and using resources (fonts, Textures, ect) from outside the engine

Separate engine project into it's own repo and generate nuget package

Make a control that iterates through the list of child spaces and draws a button for each. Clicking on the button brings the space to the top and makes it visible, or hides it.

There's no support of only drawing part of a control, which would be useful if it was only half in the window. Maybe draw them to a texture and then draw part of the texture? Possible to click on a control that's outside of its window, but checking that it's in the window's bounds solves that. Make sure to check it's in the actual window, not in like the window border.