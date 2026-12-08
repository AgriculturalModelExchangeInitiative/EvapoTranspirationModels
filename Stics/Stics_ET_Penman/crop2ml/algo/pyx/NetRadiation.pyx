netLongwaveRadiation=4.9e-9 * (pow((meanTemperature + 273.16), 4) * (0.1 + (0.9 * insolationFraction)) * (0.56 - (0.08 * sqrt(vapourPressure))))
netRadiation=(1.0 - albedo) * globalRadiation - netLongwaveRadiation
