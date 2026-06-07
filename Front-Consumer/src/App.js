import { useState } from "react";
import "./App.css";
import { OrderServiceClient } from "./generated/order_grpc_web_pb";
import { Item, OrderRequest } from "./generated/order_pb";
import logo from "./logo.svg";

function App() {
  const [formData, setFormData] = useState({
    orderId: "",
    userId: "",
    itemId: "",
    quantity: "",
  });
  const [response, setResponse] = useState(null);
  const [error, setError] = useState(null);
  const [loading, setLoading] = useState(false);

  const client = new OrderServiceClient("https://localhost:7299");

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();

    // Simple validation
    const qty = parseInt(formData.quantity) || 0;
    if (qty <= 0) {
      setError("Quantity must be at least 1");
      return;
    }
    if (qty > 1000) {
      setError("Quantity cannot exceed 1000 items per order");
      return;
    }

    setLoading(true);
    setError(null);
    setResponse(null);

    const request = new OrderRequest();
    request.setId(parseInt(formData.orderId) || 0);
    request.setUserId(parseInt(formData.userId) || 0);

    const item = new Item();
    item.setId(parseInt(formData.itemId) || 0);
    item.setQuantity(parseInt(formData.quantity) || 0);
    request.setItem(item);

    client.processOrder(request, {}, (err, res) => {
      setLoading(false);
      if (err) {
        console.error("Error:", err);
        setError(err.message);
      } else {
        console.log("Response:", res.toObject());
        setResponse(res.toObject());
      }
    });
  };

  return (
    <div className="App">
      <header className="App-header">
        <div className="container">
          <div className="brand">
            <img src={logo} className="App-logo" alt="logo" />
            <h1>ITI Practice SignalR App</h1>
          </div>

          <div className="card">
            <h2 className="card-title">Process New Order</h2>
            <form onSubmit={handleSubmit} className="order-form">
              <div className="form-group">
                <label htmlFor="orderId">Order ID</label>
                <input
                  id="orderId"
                  type="number"
                  name="orderId"
                  placeholder="e.g. 101"
                  value={formData.orderId}
                  onChange={handleChange}
                  required
                />
              </div>
              <div className="form-group">
                <label htmlFor="userId">User ID</label>
                <input
                  id="userId"
                  type="number"
                  name="userId"
                  placeholder="e.g. 50"
                  value={formData.userId}
                  onChange={handleChange}
                  required
                />
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label htmlFor="itemId">Item ID</label>
                  <input
                    id="itemId"
                    type="number"
                    name="itemId"
                    placeholder="Item#"
                    value={formData.itemId}
                    onChange={handleChange}
                    required
                  />
                </div>
                <div className="form-group">
                  <label htmlFor="quantity">Quantity</label>
                  <input
                    id="quantity"
                    type="number"
                    name="quantity"
                    placeholder="Qty"
                    value={formData.quantity}
                    onChange={handleChange}
                    min="1"
                    max="1000"
                    required
                  />
                </div>
              </div>
              <button
                type="submit"
                className={`submit-btn ${loading ? "loading" : ""}`}
                disabled={loading}
              >
                {loading ? "Processing..." : "Submit Order"}
              </button>
            </form>

            {response && (
              <div className="feedback success">
                <h3>Order Confirmed!</h3>
                <div className="feedback-content">
                  <p>
                    <strong>Status:</strong>{" "}
                    {response.success ? "Success" : "Failed"}
                  </p>
                  <p>
                    <strong>Message:</strong> {response.message}
                  </p>
                </div>
              </div>
            )}

            {error && (
              <div className="feedback error">
                <h3>Request Failed</h3>
                <p>{error}</p>
              </div>
            )}
          </div>
        </div>
      </header>
    </div>
  );
}

export default App;
