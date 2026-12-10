# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.

# MONICA's initial state: no surface water, the soil moisture a fraction of the
# field capacity (SoilColumn's layers)
cdef int i
surface_water_storage = 0.0
for i in range(no_of_soil_moisture_layers):
    soil_moisture[i] = field_capacity[i] * initial_moisture_of_fc
