cdef float STEFAN_BOLTZMANN_DAILY = 4.9e-9
cdef float ZERO_CELSIUS_IN_KELVIN = 273.16
cdef float CLOUDINESS_OFFSET = 0.1
cdef float CLOUDINESS_SLOPE = 0.9
cdef float BRUNT_A = 0.56
cdef float BRUNT_B = 0.08
netLongwaveRadiation=STEFAN_BOLTZMANN_DAILY * (pow((meanTemperature + ZERO_CELSIUS_IN_KELVIN), 4) * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE * insolationFraction)) * (BRUNT_A - (BRUNT_B * sqrt(vapourPressure))))
netRadiation=(1.0 - albedo) * globalRadiation - netLongwaveRadiation
