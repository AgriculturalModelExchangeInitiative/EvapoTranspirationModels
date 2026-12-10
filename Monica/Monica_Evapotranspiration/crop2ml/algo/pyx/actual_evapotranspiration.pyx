# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.

cdef float evaporated_from_intercept
if developmental_stage > 0:
    evaporated_from_intercept = crop_evaporated_from_intercepted
else:
    evaporated_from_intercept = 0.0

evaporated_from_surface = 0.0
actual_evaporation = 0.0
actual_transpiration = 0.0

# the day's results per layer (MONICA keeps the previous day's values on days
# without potential evapotranspiration, but doesn't use them)
cdef int i
for i in range(no_of_soil_moisture_layers):
    evaporation[i] = 0.0
    transpiration[i] = 0.0
    evapotranspiration[i] = 0.0

# a copy: the input potential_evapotranspiration is not assigned (Fortran INTENT(IN))
cdef float pot_et
pot_et = potential_evapotranspiration
cdef bool evaporation_from_surface = False
cdef float eRed1
cdef float eRed2
cdef float eRed3
cdef float eReducer
if pot_et > 0.0:
    evaporation_from_surface = False

    # If surface is water-logged, subsequent evaporation from surface water sources
    if surface_water_storage > 0.0:
        evaporation_from_surface = True

        # Water surface evaporates with Kc = 1.1.
        # / kc_factor -> ET0 and then back * 1.1 to potET
        pot_et = pot_et * (1.1 / kc_factor)

        # If a snow layer is present no water evaporates from surface water sources
        if has_snow_cover:
            evaporated_from_surface = 0.0
        elif surface_water_storage < pot_et:
            pot_et -= surface_water_storage
            evaporated_from_surface = surface_water_storage
            surface_water_storage = 0.0
        else:
            surface_water_storage -= pot_et
            evaporated_from_surface = pot_et
            pot_et = 0.0

        # / 1.1 -> ET0 and then back * kc_factor to potET
        pot_et = pot_et * (kc_factor / 1.1)

    # Evaporation from soil
    if pot_et > 0.0:
        for i in range(no_of_soil_layers):
            eRed1 = e_reducer_1(permanent_wilting_point[i], field_capacity[i], soil_moisture[i],
                                percentage_soil_coverage, pot_et,
                                evaporation_reduction_method, xsa_critical_soil_moisture)

            eRed2 = 0.0
            if float(i) >= maximum_evaporation_impact_depth:
                # layer is too deep for evaporation
                eRed2 = 0.0
            else:
                # 2nd factor to reduce actual evapotranspiration by
                # MaximumEvaporationImpactDepth and evaporation_zeta
                eRed2 = get_deprivation_factor(i + 1, maximum_evaporation_impact_depth, evaporation_zeta, layer_thickness[i])

            eRed3 = 0.0
            if i > 0 and soil_moisture[i] < soil_moisture[i - 1]:
                # 3rd factor to consider if above layer contains more water than
                # the adjacent layer below, evaporation will be significantly reduced
                eRed3 = 0.1
            else:
                eRed3 = 1.0

            # EReducer-> factor to reduce evaporation
            eReducer = eRed1 * eRed2 * eRed3

            if developmental_stage > 0:
                # vegetation is present
                # Interpolation between [0,1]
                if percentage_soil_coverage >= 0.0 and percentage_soil_coverage < 1.0:
                    evaporation[i] = (1.0 - percentage_soil_coverage) * eReducer * pot_et
                elif percentage_soil_coverage >= 1.0:
                    evaporation[i] = 0.0

                if has_snow_cover:
                    evaporation[i] = 0.0

                # Transpiration is derived from ET0; Soil coverage and Kc factors
                # already considered in crop part!
                transpiration[i] = crop_transpiration[i] #monica.cropGrowth()->get_Transpiration(i);

                # Transpiration is capped in case potential ET after surface
                # and interception evaporation has occurred on same day
                if evaporation_from_surface:
                    transpiration[i] = percentage_soil_coverage * eReducer * pot_et

            else: # no vegetation present
                if has_snow_cover:
                    evaporation[i] = 0.0
                else:
                    evaporation[i] = pot_et * eReducer
                transpiration[i] = 0.0

            evapotranspiration[i] = evaporation[i] + transpiration[i]
            soil_moisture[i] -= evapotranspiration[i] / 1000.0 / layer_thickness[i]

            # general restriction of soil moisture reduction due to evaporation
            if soil_moisture[i] < 0.01:
                soil_moisture[i] = 0.01

            actual_transpiration += transpiration[i]
            actual_evaporation += evaporation[i]

actual_evapotranspiration = actual_transpiration + actual_evaporation + evaporated_from_intercept + evaporated_from_surface

