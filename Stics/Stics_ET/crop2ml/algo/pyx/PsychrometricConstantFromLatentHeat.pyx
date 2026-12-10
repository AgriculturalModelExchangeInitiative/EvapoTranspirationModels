cdef float PROTOCOL_LATENT_HEAT_1 = 2.45
cdef float PROTOCOL_LATENT_HEAT_2 = 2.49
cdef float PROTOCOL_LATENT_HEAT_3 = 2.43
cdef float PROTOCOL_PSYCON_1 = 0.648
cdef float PROTOCOL_PSYCON_2 = 0.637
cdef float PROTOCOL_PSYCON_3 = 0.653
cdef float NOT_A_PROTOCOL_LEVEL = -1.0
if latentHeat == PROTOCOL_LATENT_HEAT_1:
    psychrometricConstant=PROTOCOL_PSYCON_1
elif latentHeat == PROTOCOL_LATENT_HEAT_2:
    psychrometricConstant=PROTOCOL_PSYCON_2
elif latentHeat == PROTOCOL_LATENT_HEAT_3:
    psychrometricConstant=PROTOCOL_PSYCON_3
else:
    psychrometricConstant=NOT_A_PROTOCOL_LEVEL
