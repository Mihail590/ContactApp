import React, { useState } from "react"

const FormContact = (props) => {
    const [contactName, setContactName] = useState("");
    const [contactEmail, setContactEmail] = useState("");
    const submit = () => {
        if (contactName === "" || contactEmail === "") return
        props.addContact(contactName, contactEmail);
        setContactName("");
        setContactEmail("");
    }
    return (
        <div>
            <div className="mb-3">
                <form>
                    <div className="mb-3">
                        <label className="mb-label"></label>
                        <input className="form-control" onChange={(e) => { setContactName(e.target.value) }} type="text" placeholder="Введите имя:" value={contactName} />
                    </div>
                    <div className="mb-3">
                        <label className="mb-label"></label>
                        <input className="form-control" onChange={(e) => { setContactEmail(e.target.value) }} type="text" placeholder="Введите e-mail:" value={contactEmail} />
                    </div>
                </form>
            </div>
            <div>
                <button className="btn btn-primary"
                    onClick={() => { submit() }}
                >Добавить контакт
                </button>
            </div>
        </div>
    )
}

export default FormContact;