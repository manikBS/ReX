import React, { useState } from "react";
import { TextField, Button, Paper, Typography, InputAdornment } from "@mui/material";
import ConstructionIcon from "@mui/icons-material/Construction";


const PlaceHolder = () => {
  const [formData, setFormData] = useState({
    firstName: "",
    lastName: "",
    email: "",
    phone: "",
    address: "",
  });

  const handleInputChange = (event) => {
    const { name, value } = event.target;
    setFormData((prevData) => ({
      ...prevData,
      [name]: value,
    }));
  };

  return (
    <div>
      <Typography variant="caption" gutterBottom>
        Schema Tree
      </Typography>
      <Paper>
        <TextField
          InputProps={{
            startAdornment: (
              <InputAdornment position="start">
                <ConstructionIcon />
              </InputAdornment>
            ),
          }}
          label="First Name"
          name="firstName"
          variant="standard"
          size="small"
          value={formData.firstName}
          onChange={handleInputChange}
        />
        <TextField
          fullWidth
          label="Last Name"
          name="lastName"
          variant="standard"
          size="small"
          value={formData.lastName}
          onChange={handleInputChange}
        />
        <TextField
          fullWidth
          label="Email"
          name="email"
          value={formData.email}
          onChange={handleInputChange}
          variant="standard"
          size="small"
        />
        <TextField
          fullWidth
          label="Phone"
          name="phone"
          value={formData.phone}
          onChange={handleInputChange}
          variant="standard"
          size="small"
        />
        <TextField
          fullWidth
          label="Address"
          name="address"
          value={formData.address}
          onChange={handleInputChange}
          variant="standard"
          size="small"
        />
      </Paper>
    </div>
  );
};

export default PlaceHolder;
