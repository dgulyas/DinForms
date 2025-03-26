# Themis Engine

Themis is the Greek goddess of justice, divine order, and law. A game engine defines the underlying order of the game.

It's built on MonoGame, which has roots in XNA.

## Features

### Spaces and Controls

Much like a file folder can contain files and other folders, creating a nested tree like structure, spaces can contain controls and other spaces. Controls are things like buttons or sprites or text fields or timers, ect.

A new space is defined by inheriting from the BaseSpace class. It should then be added to a space, unless it's the top level space, in which case it will be passed into the engine's constructor.
A new control is defined by implementing either or both of the IPaintable and IUpdatable interfaces. It should then be added to a space.

### IPaintable and IUpdatable

Controls can implement one or both of these interfaces. Something like a timer that triggers an action wouldn't need to be drawn, Something like a logo sprite might just need to be drawn, but has no logic to execute on update.

### Moving spaces

Spaces have an offset that's passed to their controls and child spaces in the a Draw function argument. This lets the space be moved around the screen and move all the spaces/controls inside of them.

### Mouse Clicks

The MouseInput class wraps the XNA MouseState class and adds some logic to detect mouse clicks and format the mouse location. It also tracks if a control has handled a click yet, so that other controls ignore it. An instance of the class is passed as an argument in the Update method.

### Colors

The static ColorScheme class tracks colors and provides a dictionary where you can add your own colors. Ideally you would load your colors into ColorScheme on start up and then have all the controls use them. Then changing colors during runtime should change them everywhere. The controls that come with the engine default to these colors.

TODO: 
Move Game inheritance from game project into engine class
Add offset to draw method
Change update to pass MouseStatus instance instead of click location