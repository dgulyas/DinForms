# Themis Engine

Themis is the Greek goddess of justice, divine order, and law. A game engine defines the underlying order of the game.

It's built on Monogame, which has roots in XNA.

## Features

### Spaces and Controls

Much like a file folder can contain files and other folders, creating a nested tree like structure, spaces can contain controls and other spaces. Controls are things like buttons or sprites or text fields or timers, ect.



### IPaintable and IUpdatable

Controls can implement one or both of these interfaces. Something like a timer that triggers an action wouldn't need to be drawn, Something like a logo sprite might just need to be drawn, but has no logic to execute on update.

### Mouse Clicks

The MouseInput class wraps the XNA MouseState class and adds some logic to detect mouse clicks and format the mouse location. It also tracks if a control has handled a click yet, so that other controls ignore it. An instance of the class is passed as an argument in the Update method.

### Colors

The static ColorScheme class tracks colors and provides a dictionary where you can add your own colors. Ideally you would load your colors into ColorScheme on start up and then have all the controls use them. Then changing colors during runtime should change them everywhere.

