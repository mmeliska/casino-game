// WAITING: the wait pieces. When you wait at a place (nurse a beer at Kasia's Tap, watch the
// lanes at Millstone Lanes, nurse a coffee at Bridgehead or the Flare, watch TV or browse the
// internet in your room at the Slack Water), the clock jumps ahead and one short piece from that
// wait's pool plays: a line overheard, a news item, a walk-on stopping by. Most are flavour; some
// are relevant, true tips about the city and the next day's weather. The city talks while you
// wait (Mike, 2026-12-13; "Waiting" in the GDD's Time and pacing). Included by northlight.ink.
//
// Each piece is a knot named wait_<pool>_<name>. Its tags come first, before any text:
//   # wait: <pool>      required: tv, internet, kasias, lanes, bridgehead or flare
//   # once              relevant pieces: they play once ever. Flavour omits it and repeats,
//                       with a cooldown.
//   # weight: N         optional, default 1 (once pieces default to 3)
//   # slots: <list>     optional, any of: morning afternoon evening late_night. Omitted: any slot
//                       the place is open. Kasia's: noon to midnight, Fri/Sat till 2:00 a.m.;
//                       the Lanes: 9:00 a.m. to midnight; Bridgehead, the Flare, the motel: always.
//   # if: <condition>   optional, may repeat (all must hold): a true/false VAR, "not <var>",
//                       "met <id>", "not met <id>", or a zero-argument wait_if_ function below
//   # plate: <plate>    required, the pool's plate
// Then the panels, then -> END. A named character's pose only if you've met them (# if: met).
// No choices: the player is just passing time.


// ---- The schedule day and the clerks ----

// The day the schedules go by: late night belongs to the day before (Mike, 2026-12-13).
=== function wait_night() ===
{hour < 6:
    ~ return day - 1
}
~ return day

// 0 is Monday (day 1 is a Monday), 4 Friday, 5 Saturday, 6 Sunday, by the schedule day.
=== function wait_weekday() ===
~ return (wait_night() - 1) % 7

// A Friday or Saturday night: Kasia's and Rosa's table go till 2:00 a.m.
=== function wait_if_weekend_night() ===
~ temp d = wait_weekday()
~ return d == 4 || d == 5

// Just after midnight on a night Kasia closed at twelve.
=== function wait_if_kasias_shut_early() ===
~ return hour < 1 && not wait_if_weekend_night()

// Kasia's kitchen closes at ten.
=== function wait_if_kitchen_closed() ===
~ return hour >= 22 || hour < 6

// Juan's late game has broken up (about 4:00 a.m.) and it isn't morning yet.
=== function wait_if_dice_broke_up() ===
~ return hour >= 4 && hour < 6

// The Lanes' desk, as MillstoneLanes.ClerkOn has it: the morning clerk till 4 p.m., the night
// clerk after; Jeff opens on even schedule days, and they swap every day.
=== function wait_if_jeff_on() ===
~ temp morning = hour >= 6 && hour < 16
~ temp jeff_opens = wait_night() % 2 == 0
~ return morning == jeff_opens

=== function wait_if_kristi_on() ===
~ return not wait_if_jeff_on()

// League night: Tuesday, 7 to 10, when the league has every lane.
=== function wait_if_league_on() ===
~ return wait_weekday() == 1 && hour >= 19 && hour < 22


// ---- The forecast ----
// forecast_sky and forecast_high are the next daytime's (today's before 6:00 a.m., else
// tomorrow's), set by the game, so a forecast always comes true.

// The sky as a weather report says it.
=== function wait_sky_phrase(s) ===
{
- s == "clear":
    ~ return "clear skies"
- s == "partly_cloudy":
    ~ return "sun and some clouds"
- s == "cloudy":
    ~ return "clouds all day"
- s == "rain":
    ~ return "rain"
- s == "storm":
    ~ return "thunderstorms"
- s == "snow":
    ~ return "snow"
- else:
    ~ return "more of the same"
}

// The newscaster's sign-off, by the forecast.
=== function wait_forecast_aside() ===
{
- forecast_sky == "storm":
    ~ return "Keep the boats in, and tie down anything the wind wants."
- forecast_sky == "snow":
    ~ return "The plows are on standby. Give yourself extra time."
- forecast_sky == "rain":
    ~ return "Bring an umbrella, or find a reason to stay in."
- forecast_high <= 15:
    ~ return "It'll be bitter. Plug in the block heater tonight."
- forecast_high >= 85:
    ~ return "It'll be a hot one. The beaches will be full."
- forecast_sky == "cloudy":
    ~ return "It's gray, but nobody needs an umbrella."
- else:
    ~ return "It's a good day to be anywhere near the lake."
}

// What the trucker at Bridgehead makes of it.
=== function wait_forecast_trucker() ===
{
- forecast_sky == "storm":
    ~ return "He says he'll sit it out on this side of the bridge."
- forecast_sky == "snow":
    ~ return "He says the bridge deck freezes first. It always does."
- forecast_sky == "rain":
    ~ return "He says the bridge deck gets slick as a bowling lane."
- forecast_high <= 15:
    ~ return "He says his diesel will gel if he stops too long."
- else:
    ~ return "He says that's good driving weather, and finishes his coffee."
}


// ======== TV (your room at the Slack Water) ========

// Tomorrow's weather, true to the forecast. It repeats: the weather changes.
=== wait_tv_forecast ===
# wait: tv
# weight: 3
# plate: motel_room
The weather comes on, with a man pointing at a map of the lake.
"{hour < 6:Today|Tomorrow}, look for {wait_sky_phrase(forecast_sky)}, with a high of {forecast_high}."
"{wait_forecast_aside()}"
-> END

=== wait_tv_lanes_ad ===
# wait: tv
# once
# plate: motel_room
A local ad comes on for Millstone Lanes, over a shot of the pinsetters.
"We open at nine in the morning, and the last frame is at midnight."
"League night is Tuesday, seven to ten. After that, the lanes are yours."
-> END

=== wait_tv_flare_ad ===
# wait: tv
# once
# if: met juan
# plate: motel_room
An ad for the Starflare Club. The rocket sign glows on the screen.
"The Flare never closes. Come on over the Long Bridge, any hour of the night."
-> END

=== wait_tv_harborlight_ad ===
# wait: tv
# plate: motel_room
An ad for the Harborlight: a lighthouse, a buffet, and a fountain lit up gold.
"Come for the buffet, stay for the show," says the voice-over.
The fountain changes colour three times before the phone number comes up.
-> END

=== wait_tv_ballgame ===
# wait: tv
# slots: afternoon evening
# plate: motel_room
The ballgame's on with the sound turned low.
Somebody hits one deep to left, and it's caught at the wall.
-> END

=== wait_tv_rerun ===
# wait: tv
# slots: late_night
# plate: motel_room
A rerun of an old detective show. You've seen this one before.
The detective gets it right just before the last commercial, like always.
-> END

=== wait_tv_pothole ===
# wait: tv
# plate: motel_room
On the local news, a reporter stands beside a pothole in the Levee.
"The city says it's on the list. It's been on the list for two years."
-> END

=== wait_tv_beagle ===
# wait: tv
# plate: motel_room
The news closes on a lost beagle found by the grain elevator.
His owner cries on camera. The beagle looks like he'd do it again.
-> END

=== wait_tv_lake_levels ===
# wait: tv
# plate: motel_room
The anchor says the lake is up two inches since last month.
He says it like good news. Nobody on the shore roads would agree.
-> END

=== wait_tv_morning_show ===
# wait: tv
# slots: morning
# plate: motel_room
A morning show is making pierogi live in the studio kitchen.
The host burns the first batch and blames the studio stove.
-> END


// ======== Internet (your room at the Slack Water) ========

=== wait_internet_kasias_hours ===
# wait: internet
# once
# plate: motel_room
On the Backwater neighbourhood page, someone asks how late Kasia's Tap stays open.
"She's open noon to midnight. Fridays and Saturdays, she goes till two."
-> END

=== wait_internet_lanes_review ===
# wait: internet
# once
# plate: motel_room
A review of Millstone Lanes, three stars out of five.
"They open at nine and close at midnight, and they mean midnight."
"The pinsetters are older than I am, but they work. The rental shoes are fine."
-> END

=== wait_internet_dice_rumour ===
# wait: internet
# once
# if: met juan
# plate: motel_room
A post on the neighbourhood page: "Anyone else hear dice behind the Lanes after midnight?"
By the time you scroll back up, the post has been taken down.
-> END

=== wait_internet_bridgehead ===
# wait: internet
# once
# if: wedding_over
# plate: motel_room
Someone on the neighbourhood page is out of gas at three in the morning.
"Bridgehead, by the Long Bridge. It never closes," somebody replies.
"The coffee's a dollar, and it tastes like a dollar," somebody else adds.
-> END

=== wait_internet_couch ===
# wait: internet
# plate: motel_room
In the classifieds, a couch is free if you can carry it down three flights.
It's been listed for six weeks. The price hasn't changed.
-> END

=== wait_internet_hydrant ===
# wait: internet
# plate: motel_room
Someone on the neighbourhood page wants to know who keeps parking at their hydrant.
Forty replies later, the hydrant's owner turns out to be the city.
-> END

=== wait_internet_old_flare ===
# wait: internet
# plate: motel_room
An old newspaper story: the Starflare Supper Club opens on the Levee waterfront.
In the photo, Mr. Hamilton cuts the ribbon in a dinner jacket.
The rocket sign behind him is brand new, and the whole crowd is wearing hats.
-> END

=== wait_internet_mill_photos ===
# wait: internet
# plate: motel_room
A thread of old photos from the mills: a shift change, a thousand lunch pails.
Somebody's posted under one: "My grandfather's the one in the third row without a hat."
-> END

=== wait_internet_old_vote ===
# wait: internet
# plate: motel_room
An old thread about the casino vote, when Backwater voted no on table games.
It has three hundred replies. Nobody in it has changed their mind.
-> END

=== wait_internet_obsidian ===
# wait: internet
# plate: motel_room
Someone on a city forum asks if anybody has been inside the Obsidian.
The only reply says, "If you have to ask, you're not a member."
-> END


// ======== Kasia's Tap (nursing a beer) ========

=== wait_kasias_rosa_nights ===
# wait: kasias
# once
# plate: kasia_bar
A man two stools down leans over to his friend.
"Rosa only deals Wednesday to Sunday, in the evenings. Mondays and Tuesdays she's off."
"Fridays and Saturdays she goes till two, same as the bar."
-> END

=== wait_kasias_late_tonight ===
# wait: kasias
# once
# slots: afternoon evening
# if: met kasia
# plate: kasia_bar
A regular asks Kasia if she's staying open late tonight.
# pose: kasia_neutral
{wait_if_weekend_night():
    KASIA: I am tonight. Fridays and Saturdays, I'm open till two.
- else:
    KASIA: Not tonight. I close at midnight, except Fridays and Saturdays.
    KASIA: On those nights I'm open till two.
}
-> END

=== wait_kasias_tuesday_lanes ===
# wait: kasias
# once
# plate: kasia_bar
A regular settles up his tab and explains to the man beside him.
"On Tuesdays half this bar goes bowling. Rosa's off, and it's league night."
-> END

=== wait_kasias_late_game ===
# wait: kasias
# once
# slots: afternoon evening
# if: met juan
# plate: kasia_bar
A regular orders a coffee instead of a beer and rubs his eyes.
"I was out behind the Lanes last night. Juan's game starts after midnight."
"It broke up about four. I should have gone home at one."
-> END

=== wait_kasias_kitchen ===
# wait: kasias
# if: met kasia
# if: wait_if_kitchen_closed
# plate: kasia_bar
A man at the end of the bar asks if there's any pierogi left.
# pose: kasia_neutral
KASIA: The kitchen closes at ten, but there's pierogi left if you're not fussy.
-> END

=== wait_kasias_weather ===
# wait: kasias
# plate: kasia_bar
The door opens, and a regular comes in off the street.
{
- sky == "storm":
    "Half the block just lost power. You're lucky the lights are still on in here."
- raining():
    "It's coming down sideways. My umbrella went inside out at the mill gate."
- snowing():
    "The plows haven't been down this street once today, and I've been watching."
- bitter():
    "My car wouldn't start, so I walked. I can't feel my ears."
- sweltering():
    "It's hotter than the mill floor out there. Is that fan even on?"
- else:
    "It's nice out. I almost didn't come in."
    He takes his usual stool anyway.
}
-> END

=== wait_kasias_shifts ===
# wait: kasias
# plate: kasia_bar
Two retirees argue about which shift at the mill was worse.
"Third shift was the worst. You never once saw your kids awake."
"On first shift, you never once saw your bed."
-> END

=== wait_kasias_ballgame ===
# wait: kasias
# slots: afternoon evening
# plate: kasia_bar
The bar TV has the ballgame on. Somebody groans at a strikeout.
Somebody else says he called it. Nobody heard him call it.
-> END

=== wait_kasias_ledger ===
# wait: kasias
# if: met kasia
# plate: kasia_bar
A man slides a folded twenty across the bar without a word.
# pose: kasia_neutral
KASIA: Thank you. Same time next week, then.
# pose: none
She tucks the twenty in the register and doesn't make a show of it.
-> END

=== wait_kasias_wedding_cake ===
# wait: kasias
# if: wedding_over
# plate: kasia_bar
A woman tells the bar about the wedding upstairs the other Saturday.
"The cake was better than the one at my own wedding. I'll say it."
-> END


// ======== Millstone Lanes (watching the lanes) ========

=== wait_lanes_league_night ===
# wait: lanes
# once
# plate: lanes_lanes
A bowler polishing his ball talks to nobody in particular.
"League's Tuesday nights, seven to ten. After ten, the lanes are open to anybody."
-> END

=== wait_lanes_shift_change ===
# wait: lanes
# once
# plate: lanes_lanes
Two bowlers try to work out who's on the desk tomorrow.
"Jeff and Kristi swap every day. Whoever closes tonight opens in the morning."
"The night clerk comes on at four. That part never changes."
-> END

=== wait_lanes_nine_sharp ===
# wait: lanes
# once
# slots: morning
# plate: lanes_lanes
A retiree in a windbreaker laces up on the bench beside you.
"I'm here every day at nine, when they unlock the doors. I'm never late."
-> END

=== wait_lanes_late_game ===
# wait: lanes
# once
# slots: evening
# if: met juan
# plate: lanes_lanes
A bowler zips his bag and checks the clock.
"I'm going home. The late game out back doesn't start till midnight."
"Last time I stayed for it, I didn't get home till sunrise."
-> END

=== wait_lanes_pinsetter ===
# wait: lanes
# if: met juan
# plate: lanes_lanes
Somewhere behind lane six, a wrench clatters to the floor.
# pose: juan_flat
JUAN: It's fine. Everybody keep bowling. It's fine.
-> END

=== wait_lanes_kristi_shoes ===
# wait: lanes
# if: met kristi
# if: wait_if_kristi_on
# plate: lanes_lanes
A man in socks asks the desk for shoes.
# pose: kristi_neutral
KRISTI: Those are tens. You're on lane eight. Spray them when you're done.
-> END

=== wait_lanes_jeff_story ===
# wait: lanes
# if: met jeff
# if: wait_if_jeff_on
# plate: lanes_lanes
# pose: jeff_neutral
JEFF: Ope, somebody on lane twelve just rolled a 220. Good for him.
-> END

=== wait_lanes_split ===
# wait: lanes
# if: not wait_if_league_on
# plate: lanes_lanes
A kid leaves the seven-ten split and stares at it like it insulted his family.
His dad tells him the pros miss that one too. The kid doesn't believe him.
-> END

=== wait_lanes_couple ===
# wait: lanes
# if: not wait_if_league_on
# plate: lanes_lanes
The old couple on lane five bowl in matching sweaters.
She beats him by eleven pins. He buys the pop, like always.
-> END

=== wait_lanes_pop_can ===
# wait: lanes
# plate: lanes_lanes
Somebody leaves a pop can on the ball return and wanders off.
A league bowler moves it to the trash without a word.
-> END


// ======== Bridgehead Fuel & Food (nursing a coffee) ========

// Tomorrow's weather off the radio. It repeats: the weather changes.
=== wait_bridgehead_forecast ===
# wait: bridgehead
# weight: 2
# plate: bridgehead_store
A trucker stirs his coffee while the radio on the counter gives the weather.
"Look for {wait_sky_phrase(forecast_sky)} {hour < 6:today|tomorrow}, with a high of {forecast_high}."
{wait_forecast_trucker()}
-> END

=== wait_bridgehead_never_closes ===
# wait: bridgehead
# once
# if: met mitch
# plate: bridgehead_store
A woman at the counter asks Mitch what time he closes.
# pose: mitch_neutral
MITCH: We don't close. We never have.
-> END

=== wait_bridgehead_night_shift ===
# wait: bridgehead
# once
# slots: evening late_night
# plate: bridgehead_store
A nurse in scrubs buys two coffees and a bag of pretzels.
"Night shift," she tells the counter. "You and the Flare are all that's open."
-> END

=== wait_bridgehead_flare_shift ===
# wait: bridgehead
# once
# if: met mitch
# plate: bridgehead_store
A dealer from the Flare buys a coffee on her way over the bridge.
She tells Mitch the Flare never closes, so somebody's always heading to work.
-> END

=== wait_bridgehead_pump_two ===
# wait: bridgehead
# if: met mitch
# plate: bridgehead_store
Out on the forecourt, somebody bangs on pump two with the flat of his hand.
# pose: mitch_neutral
MITCH: Squeeze it twice. He'll figure it out.
-> END

=== wait_bridgehead_scratcher ===
# wait: bridgehead
# plate: bridgehead_store
A woman scratches a ticket at the counter and wins two dollars.
She buys two more tickets with it. Neither one wins.
-> END

=== wait_bridgehead_racing_form ===
# wait: bridgehead
# if: met mitch
# plate: bridgehead_store
Mitch circles something in a racing form, then crosses it out again.
-> END

=== wait_bridgehead_weather ===
# wait: bridgehead
# plate: bridgehead_store
{
- sky == "storm":
    Lightning flashes over the river. The lights blink, and the coolers hum back on.
- raining():
    A trucker drips all over the mat and says the bridge deck is like glass.
- snowing():
    The plow driver comes in for coffee. He says the bridge is a skating rink.
- bitter():
    A trucker buys every packet of hand warmers on the rack.
- sweltering():
    A kid buys a slushie and drinks it standing in the open cooler door.
- else:
    A trucker says the bridge was quiet. He sounds a little disappointed.
}
-> END

=== wait_bridgehead_rocket ===
# wait: bridgehead
# slots: late_night
# plate: bridgehead_store
A man in from the bridge says the rocket sign flickered as he crossed.
"It held, though," he says. "It always does."
-> END

=== wait_bridgehead_hot_dogs ===
# wait: bridgehead
# plate: bridgehead_store
The roller is still turning the same two hot dogs from when you came in.
Nobody buys either one.
-> END


// ======== The Flare (nursing a coffee) ========

=== wait_flare_never_closes ===
# wait: flare
# once
# slots: afternoon evening late_night
# if: met pete
# plate: flare_floor
# pose: pete_neutral
PETE: Forty-one years, {kid()}, and these doors have never been locked.
-> END

=== wait_flare_after_kasias ===
# wait: flare
# once
# slots: late_night
# if: wait_if_kasias_shut_early
# plate: flare_floor
Just after midnight, a few Backwater faces drift in off the bridge.
"Kasia closed at twelve," one of them says. "So here we are."
-> END

=== wait_flare_after_the_late_game ===
# wait: flare
# once
# slots: late_night
# if: met juan
# if: wait_if_dice_broke_up
# plate: flare_floor
A man comes in with chalk dust on the knees of his jeans.
"The game behind the Lanes broke up at four. I'm not ready for bed."
-> END

=== wait_flare_gus_coffee ===
# wait: flare
# slots: morning afternoon evening
# if: met gus
# plate: flare_floor
# pose: gus_old_days
GUS: When this was my dad's place, he knew every name on this floor.
GUS: He knew what they drank, and their kids' names too.
# pose: gus_welcome
GUS: Anyway. Coffee?
-> END

=== wait_flare_jalen_refill ===
# wait: flare
# slots: evening late_night
# if: met jalen
# plate: flare_floor
# pose: jalen_neutral
JALEN: Excuse me{sir()}. I thought you might like a refill on that coffee.
# pose: none
He's gone again before you can thank him.
-> END

=== wait_flare_big_bet ===
# wait: flare
# plate: flare_floor
A man in a camel coat bets a hundred on one hand, the table limit.
He wins, tips the dealer, and leaves before he can lose it back.
-> END

=== wait_flare_keno ===
# wait: flare
# plate: flare_floor
The keno board lights up with a new game. Nobody on the floor looks up.
-> END

=== wait_flare_lights_out ===
# wait: flare
# if: saw_notice
# plate: flare_floor_night_decline
A dealer on break looks up. Half the starburst lights are dark now.
"Nobody's coming to fix those," she says, and goes back to her table.
-> END

=== wait_flare_rocket_wheel ===
# wait: flare
# plate: flare_floor
Someone spins the Rocket Wheel, and the whole bank of slots chimes along.
It lands on the smallest prize. He spins again.
-> END

=== wait_flare_dealers_break ===
# wait: flare
# plate: flare_floor
Two dealers on break split a sandwich and argue about the ballgame.
Neither one of them saw it. They argue anyway.
-> END
