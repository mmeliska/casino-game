// BRIDGEHEAD FUEL & FOOD: the Bridges, the Backwater foot of the Long Bridge. Mitch at the
// counter, the store's cheap machines, the forecourt. Included by northlight.ink.
// Plates name the view (bridgehead_forecourt, bridgehead_store); the game picks the day or
// night plate, and the snow one in winter. The race book out back (R5) isn't built yet.

// The day you first stopped, so the trucker isn't at the pumps the same night.
VAR met_mitch_day = 0
// The trucker short on diesel (S3): he's been at the pumps, whatever you did, and whether
// you spotted him the twenty, with the day you did (the seed's reveal waits on it).
VAR trucker_passed = false
VAR helped_trucker = false
VAR helped_trucker_day = 0


// Over the bridge (A1.6): the last stop on the Backwater side, on your way to the Starflare.
=== bridgehead_first ===
~ met += mitch
~ met_mitch_day = day
# plate: bridgehead_forecourt
Last lights before the Long Bridge. The rocket sign is on the far side.
# plate: bridgehead_store
The fluorescents hum. Slot machines line the wall, with a poker machine at the end.
# pose: mitch_neutral
MITCH: Pumps are prepay. Coffee's a dollar.
* [Lay a ten on the counter for pump two. (-$10)]
    MITCH: Pump two's temperamental. Has been since I started.
    ~ spend(10)
    MITCH: Squeeze it twice.
* [Pour a coffee. (-$1)]
    ~ spend(1)
    MITCH: Cream's out. Cream's always out.
* [Ask the way to the Starflare.]
    # pose: mitch_shrug
    MITCH: It's over the bridge. Look up and you'll see the rocket.
- # pose: mitch_neutral
* [Nod at the machines.]
    MITCH: That's six-five poker. It's the worst pay in town.
    MITCH: People play it anyway. They're on their way somewhere.
* [Nod at the door behind him.]
    # pose: mitch_shrug
    MITCH: That's the stockroom. The motor oil's back there.
- # pose: mitch_neutral
MITCH: You going over? Everybody's going over.
-> END


// Mitch at the counter, any visit after: clipped, horses and prices. The back door is a
// stockroom until he trusts you (R5).
=== mitch_again ===
# plate: bridgehead_store
# pose: mitch_neutral
{
- sky == "storm":
    MITCH: {~If the power goes, the register still works. It's cash only, though.|Nobody pumps gas in this. That suits me fine.}
- raining():
    MITCH: {~The mop's by the door. Use it.|The canopy leaks over pump three. It has for years.}
- snowing():
    MITCH: {~Salt's ten bucks a bag today. It was eight yesterday.|The plow driver buys a coffee and leaves. He's my best customer.}
- bitter():
    MITCH: {~Diesel gels in this cold. The truckers love me today.|The door doesn't close all the way. Keep your coat on.}
- sweltering():
    MITCH: {~The cooler's out of ice. Don't ask.|The blacktop's soft out there. Mind your shoes.}
- else:
    MITCH: {~Coffee's a dollar, same as yesterday.|Gas went up four cents. Nobody asked me.|Scratchers are a buck to five. The good ones went this morning.|You again? The machines are right where you left them.|The track's dark this week. There's nothing to watch but the pumps.}
}
+ [Pour a coffee. (-$1)]
    ~ spend(1)
    MITCH: {~Lids are on the left.|It's been burnt since six.|Cream's out.}
    -> END
+ [Ask about the door behind him.]
    # pose: mitch_shrug
    MITCH: {~What door.|It's the stockroom.|It's motor oil back there. You want a case?}
    -> END
+ [Ask about pump two.]
    MITCH: {~Pump two's temperamental. Has been since I started.|Squeeze it twice, then once more.|It works when it wants to, like everybody.}
    -> END
+ [Leave him to the register. #back]
    -> END


// The trucker short on diesel (S3): a night at the pumps after your first stop. Spot him the
// twenty or don't. He remembers on the Flare's last night (A3.3).
=== trucker ===
~ trucker_passed = true
# plate: bridgehead_forecourt
# pose: trucker_neutral
A flatbed at pump one. Its driver counts bills on the hood.
# pose: trucker_short
TRUCKER: Card won't go through. I'm twenty short on diesel.
TRUCKER: I've got a load due up north by morning.
* [Hand him a twenty. (-$20)]
    ~ spend(20)
    ~ helped_trucker = true
    ~ helped_trucker_day = day
    ~ lean("generous")
    # pose: trucker_thanks
    TRUCKER: That's decent of you. I'm over this bridge every week.
    TRUCKER: If anything heavy ever needs moving, you come find me.
* [Point him at the counter.]
    ~ lean("tight")
    # pose: trucker_neutral
    TRUCKER: I asked him already. He laughed.
    TRUCKER: I'll find a machine somewhere.
* [Walk past him to the door.]
    ~ lean("tight")
    # pose: trucker_neutral
    He goes back to counting.
- -> END


// Getting up from the poker machine: Mitch, without looking up.
=== bridgehead_get_up ===
# plate: bridgehead_store
# pose: mitch_neutral
{
- broke:
    MITCH: You're tapped out? Coffee's still a dollar.
- sitting_net > 0:
    MITCH: {~It paid out? Write down the date.|Huh. It does that sometimes.}
- sitting_net < 0:
    MITCH: {~It's six-five poker. That's how it goes.|The machine says thanks.}
- else:
    MITCH: You broke even. Around here, that's a win.
}
-> END


// Getting up from the three-reel by the scratcher rack: Mitch, still not looking up.
=== bridgehead_slots_get_up ===
# plate: bridgehead_store
# pose: mitch_neutral
{
- broke:
    MITCH: You're tapped out? Coffee's still a dollar.
- sitting_net > 0:
    MITCH: {~Those things pay? Don't tell the others.|Cherries, huh? Lucky you.}
- sitting_net < 0:
    MITCH: {~That wall eats dollars.|It keeps the lights on in here.}
- else:
    MITCH: You broke even. Around here, that's a win.
}
-> END


// Stepping away from the scratcher rack: Mitch sweeps the shavings off his counter.
=== bridgehead_scratchers_get_up ===
# plate: bridgehead_store
# pose: mitch_neutral
{
- broke:
    MITCH: You're tapped out? Coffee's still a dollar.
- sitting_net > 0:
    MITCH: {~You got a winner? I'll pay it out of the drawer.|Huh. That roll's been cold all week.}
- sitting_net < 0:
    MITCH: {~Shavings go in the can, not on my counter.|I told you. The good ones went this morning.}
- else:
    MITCH: You broke even. Around here, that's a win.
}
-> END
