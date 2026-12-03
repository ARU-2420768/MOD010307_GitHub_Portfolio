
Profiling and Optimisation




Investigating the code I could see that I had called 2 initial calls to generate ski slope slices then created a loop to generate 60 others

![Initial Code for Gates Prefab Manager](Images/InitialCode.jpg)

Each prefab had a script attached that would move the prefab on each frame:

![Initial Code for Prefab Manager](Images/PrefabManager1.jpg)

As there are now 62 prefab frames within the game - 2 initially and the 60 created through the loop - we need to review how we can optimise this.

When we play the game we can see that 62 clones are being displayed:

![62 Clones](Images/62ClonesOnScreen.jpg)


And each clone is called on update :

![Profiling - Before](Images/Before.jpg)

But there is only room on the game area for 11 to be displayed at once.

If we specify to only create 11 prefabs slices:

![62 Clones](Images/11ClonesCreated.jpg)

And when each of the prefab clones reaches the top of the screen it invokes and event to create a new clone and destroys itself:

![62 Clones](Images/DestroyingTheObject.jpg)

Then we only have 11 clones on the screen at one time:

![Profiling - Before](Images/After.jpg)




